using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using CITTADB_MVC.Models;
using CITTADB_MVC.utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using pos_backend.Exceptions;

namespace CITTADB_MVC.services
{
    public interface IAuthService
    {
        Task<LoginResponse> AuthenticateAsync(LoginRequest request);
        Task<bool> ValidatePasswordAsync(string user_id, string password, string timestamp, string org_code);
        string GenerateTimestamp();
        Task<TokenResponse> RefreshTokenAsync(string refreshToken);
    }
    public class AuthService : IAuthService
    {
        private readonly IControlDbService _controlDbService;
        private readonly ILogger<AuthService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IDbConnectionFactory _dbFactory;
        private readonly IInitDataService _initDataService;
        private readonly JwtSettings _jwtSettings;
        private const string seed = "2uoP0C1tH3x2God0";

        public AuthService(
            IControlDbService controlDbService,
            ILogger<AuthService> logger,
            IMemoryCache cache,
            IDbConnectionFactory dbFactory,
JwtSettings jwtSettings,

            IInitDataService initDataService
            )
        {
            _controlDbService = controlDbService;
            _logger = logger;
            _cache = cache;
            _dbFactory = dbFactory;
            _initDataService = initDataService;
            _jwtSettings = jwtSettings;
            Console.WriteLine(_jwtSettings);
        }
        public async Task<TokenResponse> RefreshTokenAsync(string refreshToken)
        {
            var cacheKey = $"refresh_{refreshToken}";

            if (!_cache.TryGetValue(cacheKey, out dynamic tokenData))
            {
                throw new AuthenticationException("Invalid refresh token");
            }

            string userId = tokenData.userId;
            string orgCode = tokenData.orgCode;

            var user = await GetByUserCodeAsync(userId, orgCode);

            if (user == null)
                throw new AuthenticationException("User not found");

            // generate new tokens
            var newAccessToken = GenerateJwtToken(user, orgCode);
            var newRefreshToken = GenerateRefreshToken();

            // delete old refresh token
            _cache.Remove(cacheKey);

            // store new one
            StoreRefreshToken(newRefreshToken, userId, orgCode);

            return new TokenResponse
            {
                access_token = newAccessToken,
                refresh_token = newRefreshToken,
                expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes)
            };
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private string GenerateJwtToken(VwUser user, string orgCode)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Convert.FromBase64String(_jwtSettings.Secret);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.user_code),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("user_id", user.user_code),
                new Claim("user_name", user.name1 ?? ""),
                new Claim("user_type", user.type1 ?? ""),
                new Claim("org_code", orgCode),
                new Claim("email", user.email_address ?? "")
            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private void StoreRefreshToken(string refreshToken, string userId, string orgCode)
        {
            var cacheKey = $"refresh_{refreshToken}";

            _cache.Set(cacheKey,
                new { userId, orgCode },
                TimeSpan.FromDays(_jwtSettings.RefreshTokenExpirationDays)); // refresh token lifetime
        }
        private async Task<VwUser> GetByUsernameAsync(string username, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                {
                    throw new ArgumentException("Organization code is required", nameof(org_code));
                }

                // Use company-specific connection
                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);
                await connection.OpenAsync();

                var sql = @"
                    SELECT * FROM vw_user 
                    WHERE user_code = @username";

                var user = await connection.QueryFirstOrDefaultAsync<VwUser>(sql, new { username });

                if (user == null)
                {
                    _logger.LogDebug("User not found by username: {username} in company {org_code}", username, org_code);
                }

                return user;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by username {username} in company {org_code}", username, org_code);
                throw;
            }

        }
        public async Task<VwUser> GetByUserCodeAsync(string user_code, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                {
                    throw new ArgumentException("Organization code is required", nameof(org_code));
                }

                // Use company-specific connection
                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    SELECT * FROM vw_user 
                    WHERE user_code = @user_code";

                var user = await connection.QueryFirstOrDefaultAsync<VwUser>(sql, new { user_code });

                if (user == null)
                {
                    _logger.LogDebug("User not found: {user_code} in company {org_code}", user_code, org_code);
                }
                else
                {
                    _logger.LogDebug("Found user: {user_code} in company {org_code}", user_code, org_code);
                }
                return user;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}. Check credentials in citta_001 table.", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}. Check database credentials.", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by code {user_code} in company {org_code}", user_code, org_code);
                throw;
            }
        }
        public async Task<bool> UpdateLockStatusAsync(string staff_number, string locked_flag, int? count_user, DateTime? locked_date, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    UPDATE tab_staff 
                    SET locked_flag = @locked_flag,
                        count_user = @count_user,
                        locked_date = @locked_date
                    WHERE staff_number = @staff_number";

                var parameters = new
                {
                    staff_number,
                    locked_flag,
                    count_user,
                    locked_date = locked_date ?? DateTime.UtcNow // Default to current date if null
                };

                var rowsAffected = await connection.ExecuteAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating lock status for staff {staff_number}", staff_number);
                throw;
            }
        }
        public async Task<bool> UpdateLockStatusAsyncLocal(string user_code, string locked_flag, int? count_user, DateTime? locked_date, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    UPDATE tab_local_user 
                    SET locked_flag = @locked_flag,
                        count_user = @count_user,
                        locked_date = @locked_date
                    WHERE user_code = @user_code";

                var parameters = new
                {
                    user_code,
                    locked_flag,
                    count_user,
                    locked_date
                };
                var rowsAffected = await connection.ExecuteAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating lock status for local user {user_code}", user_code);
                throw;
            }
        }
        public async Task<bool> ResetFailedAttemptsAsync(string staff_number, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    UPDATE tab_staff 
                    SET count_user = 0,
                        locked_flag = 'N',
                        locked_date = @default_date
                    WHERE staff_number = @staff_number";

                var parameters = new
                {
                    staff_number,
                    default_date = DateTime.UtcNow // Always provide a valid date
                };
                var rowsAffected = await connection.ExecuteAsync(sql, parameters);
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting failed attempts for staff {staff_number}", staff_number);
                throw;
            }
        }
        public async Task<bool> ResetFailedAttemptsAsyncLocal(string user_code, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    UPDATE tab_local_user 
                    SET count_user = 0,
                        locked_flag = 'N',
                        locked_date = NULL
                    WHERE user_code = @user_code";

                var rowsAffected = await connection.ExecuteAsync(sql, new { user_code });
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting failed attempts for local user {user_code}", user_code);
                throw;
            }
        }

        private async Task ResetFailedAttemptsAsync(string user_id, string user_type, string org_code)
        {
            if (user_type == "staff")
            {
                await ResetFailedAttemptsAsync(user_id, org_code);
            }
            else
            {
                await ResetFailedAttemptsAsyncLocal(user_id, org_code);
            }
        }
        public async Task LockUserAccountAsync(string user_id, string user_type, string org_code)
        {
            var new_count = 1;
            var user = await GetByUserCodeAsync(user_id, org_code);
            if (user != null)
            {
                new_count = (user.count_user ?? 0) + 1;
            }

            var locked_flag = new_count >= 3 ? "Y" : "N";
            var locked_date = new_count >= 3 ? DateTime.UtcNow : (DateTime?)null;

            if (user_type == "staff")
            {
                await UpdateLockStatusAsync(user_id, locked_flag, new_count, locked_date, org_code);
            }
            else
            {
                await UpdateLockStatusAsyncLocal(user_id, locked_flag, new_count, locked_date, org_code);
            }
        }
        public async Task UpdateLoginAttemptsAsync(string user_id, bool success, string org_code)
        {
            var user = await GetByUserCodeAsync(user_id, org_code);
            if (user == null) return;

            if (success)
            {
                await ResetFailedAttemptsAsync(user_id, user.type1, org_code);
            }
            else
            {
                var new_count = (user.count_user ?? 0) + 1;
                var locked_flag = new_count >= 3 ? "Y" : "N";
                var locked_date = new_count >= 3 ? DateTime.UtcNow : (DateTime?)null;

                if (user.type1 == "staff")
                {
                    await UpdateLockStatusAsync(user_id, locked_flag, new_count, locked_date, org_code);
                }
                else
                {
                    await UpdateLockStatusAsyncLocal(user_id, locked_flag, new_count, locked_date, org_code);
                }
            }
        }

        public async Task<LoginResponse> AuthenticateAsync(LoginRequest request)
        {
            try
            {


                // Validate company exists
                var company = await _controlDbService.GetByCompanyCodeAsync(request.org_code!);
                if (company == null)
                {
                    throw new AuthenticationException("Invalid organization code");
                }

                // Get user from vw_user view
                var user = await GetByUsernameAsync(request.staffCode!, request.org_code!);
                if (user == null)
                {
                    await UpdateLoginAttemptsAsync(request.staffCode!, false, request.org_code!);
                    throw new AuthenticationException("Invalid username or password");
                }

                // Check if account is locked
                if (user.locked_flag == "Y")
                {
                    throw new AccountLockedException($"Account is locked ");
                }

                // Validate password
                if (string.IsNullOrEmpty(request.timestamp))
                {
                    throw new InvalidOperationException("Timestamp is required for password validation");
                }
                var is_valid = await ValidatePasswordAsync(user.user_code, request.password!, request.timestamp, request.org_code!);
                if (!is_valid)
                {
                    await LockUserAccountAsync(user.user_code, user.type1, request.org_code!);
                    throw new AuthenticationException("Invalid username or password");
                }

                // Reset failed attempts on successful login
                await ResetFailedAttemptsAsync(user.user_code, user.type1, request.org_code!);

                // Update last login
                await UpdateLastLoginAsync(user.user_code, user.type1, request.org_code!);

                // Execute init_login procedure
                await _initDataService.ExecuteInitLoginAsync(user.user_code, request.org_code!);
                // Check for errors
                var errors = await _initDataService.GetUserErrorsAsync(user.user_code, request.org_code!);
                var error_list = errors.ToList();
                foreach (var error in error_list)
                {
                    if (error.name1 == "err1")
                    {
                        throw new InvalidOperationException(error.cvalue);
                    }
                }

                // Get user init data
                var init_data = await _initDataService.GetUserInitDataAsync(user.user_code, request.org_code!);

                // Get password policy
                var policy = await GetPasswordPolicyAsync(request.org_code!);

                // Check approval flag from errors
                var approval_flag = true;
                if (error_list.Any(e => e.name1 == "err2"))
                {
                    approval_flag = false;
                }
                var accessToken = GenerateJwtToken(user, request.org_code!);

                var refreshToken = GenerateRefreshToken();

                StoreRefreshToken(refreshToken, user.user_code, request.org_code!);
                var response = new LoginResponse
                {
                    success = true,
                    message = "Login successful",
                    token = new TokenResponse
                    {
                        access_token = accessToken,
                        refresh_token = refreshToken,
                        expires = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes)
                    },
                    user = new UserInfo
                    {
                        user_id = user.user_code,
                        name = user.name1,
                        email = user.email_address,
                        user_type = user.type1,
                        requires_password_change = user.change_flag == "Y",
                        last_login = user.last_login,
                        is_locked = user.locked_flag == "Y",
                        user_group = user.user_group,
                        branch_code = init_data?.column35,
                        time_zone = init_data?.column40,
                        base_currency = init_data?.column20,
                    },
                    company = new CompanyInfo
                    {
                        company_code = request.org_code,
                        company_name = company.company_name,
                        database_code = company.data_code2,
                        base_currency = init_data?.column20,
                        base_currency_description = init_data?.column21,
                        multi_currency_enabled = init_data?.column23 == "Y",
                        approval_enabled = init_data?.column26 == "Y" && approval_flag,
                        time_zone = init_data?.column40,
                        branch_label = init_data?.column19,
                        server_name = company.server_name,
                        database_name = company.database_name
                    },
                    policy = policy,
                    expires = DateTime.UtcNow.AddHours(8),
                    session = new SessionInfo
                    {
                        session_id = Guid.NewGuid().ToString(),
                        created_at = DateTime.UtcNow,
                        expires_at = DateTime.UtcNow.AddHours(8),
                        user_id = user.user_code,
                    }
                };

                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private async Task<bool> UpdateLoginInfoAsync(string staff_number, DateTime last_login, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);
                var sql = @"
                    UPDATE tab_staff 
                    SET last_login = @last_login
                    WHERE staff_number = @staff_number";

                var rowsAffected = await connection.ExecuteAsync(sql, new { staff_number, last_login });
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating login info for staff {staff_number}", staff_number);
                throw;
            }
        }
        public async Task<bool> UpdateLoginInfoAsyncLocal(string user_code, DateTime last_login, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"
                    UPDATE tab_local_user 
                    SET last_login = @last_login
                    WHERE user_code = @user_code";

                var rowsAffected = await connection.ExecuteAsync(sql, new { user_code, last_login });
                return rowsAffected > 0;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating login info for local user {user_code}", user_code);
                throw;
            }
        }
        private async Task UpdateLastLoginAsync(string user_id, string user_type, string org_code)
        {
            if (user_type == "staff")
            {
                await UpdateLoginInfoAsync(user_id, DateTime.UtcNow, org_code);
            }
            else
            {
                await UpdateLoginInfoAsyncLocal(user_id, DateTime.UtcNow, org_code);
            }
        }

        private async Task<TabTrainDefault> GetByDefaultCodeAsync(string default_code, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                    throw new ArgumentException("Organization code is required", nameof(org_code));

                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                var sql = @"SELECT * FROM tab_train_default WHERE default_code = @default_code";
                return await connection.QueryFirstOrDefaultAsync<TabTrainDefault>(sql, new { default_code });
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting train default by code {default_code}", default_code);
                throw;
            }
        }

        public async Task<PasswordPolicy> GetPasswordPolicyAsync(string org_code)
        {
            var cacheKey = $"PasswordPolicy_{org_code}";

            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                var policyData = await GetByDefaultCodeAsync("PASS", org_code);
            if (policyData == null)
                {
                    return new PasswordPolicy
                    {
                        minimum_length = 8,
                        require_uppercase = true,
                        require_lowercase = true,
                        require_numbers = true,
                        password_history_count = 5,
                        security_question_enabled = false
                    };
                }

                int.TryParse(policyData.field5, out int minLength);

                return new PasswordPolicy
                {
                    minimum_length = minLength,
                    require_uppercase = policyData.field8 == "Y",
                    require_lowercase = policyData.field8 == "Y",
                    require_numbers = policyData.field8 == "Y",
                    require_special_characters = policyData.field8 == "Y",
                    prevent_sequential_chars = policyData.field8 == "Y",
                    password_history_count = 6,
                    require_security_question = policyData.field1 == "Y",
                    security_question_enabled = policyData.field1 == "Y"
                };
            });
        }


        public string GenerateTimestamp()
        {
            var now = DateTime.Now;

            string s1 = "0" + now.Hour.ToString();
            string s2 = "0" + now.Minute.ToString();
            string s3 = "0" + now.Second.ToString();

            string secs = s2.Substring(s2.Length - 2, 2) +
                          s3.Substring(s3.Length - 2, 2) +
                          s1.Substring(s1.Length - 2, 2);

            return secs;
        }

        public async Task<bool> ValidatePasswordAsync(string user_id, string password, string timestamp, string org_code)
        {
            var user = await GetByUserCodeAsync(user_id, org_code);
            if (user == null) return false;


            var company = await _controlDbService.GetByCompanyCodeAsync(org_code);
            if (company == null)
            {
                return false;
            }

            var encrypted_password = Ccheckg.get_encrytvalue(password, timestamp);

            var stored_password_decoded = Ccheckg.base_decode(user.password_user);

            var isValid = stored_password_decoded == encrypted_password;

            return isValid;
        }
    }
}