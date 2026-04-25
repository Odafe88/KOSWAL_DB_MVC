using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using CITTADB_MVC.Models;
using CITTADB_MVC.utilities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;

namespace CITTADB_MVC.services
{
    public interface IControlDbService
    {
        Task<Citta001?> GetByCompanyCodeAsync(string company_code);
        Task<string?> GetConnectionStringAsync(string company_code);
        Task<bool> CompanyExistsAsync(string company_code);
        Task<IEnumerable<Citta001>> GetAllAsync();
    }
    public class controlDbService : IControlDbService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<controlDbService> _logger;
        private readonly IMemoryCache _cache;
        private readonly string _controlConnectionString;

        private readonly IPasswordService _passwordService;
        private readonly ISoftTextConfiguration _softConfig;
        public controlDbService(
            IConfiguration configuration,
            ILogger<controlDbService> logger,
            IMemoryCache cache,
                IPasswordService passwordService,
                ISoftTextConfiguration softConfig)
        {
            _configuration = configuration;
            _logger = logger;
            _cache = cache;
            _passwordService = passwordService;
            _softConfig = softConfig;

            _controlConnectionString = _configuration.GetConnectionString("ControlConnection")
                                 ?? softConfig.GetConnectionString();

            if (string.IsNullOrEmpty(_controlConnectionString))
            {
                throw new InvalidOperationException(
                    "No connection string configured. Check appsettings.json or soft.txt");
            }

            _logger.LogInformation("ControlDbService initialized using {Source}",
              _configuration.GetConnectionString("ControlConnection") != null ? "appsettings" : "soft.txt");
        }

        public async Task<bool> CompanyExistsAsync(string company_code)
        {
            try
            {
                var cacheKey = $"CompanyExists_{company_code}";

                return await _cache.GetOrCreateAsync(cacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

                    var company = await GetByCompanyCodeAsync(company_code);
                    var exists = company != null;

                    _logger.LogDebug("Company existence check for {company_code}: {exists}", company_code, exists);
                    return exists;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if company exists {company_code}", company_code);
                return false;
            }

        }

        public async Task<IEnumerable<Citta001>> GetAllAsync()
        {
            try
            {
                var cacheKey = "AllCompanies";

                return await _cache.GetOrCreateAsync(cacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15);

                    using var connection = new SqlConnection(_controlConnectionString);
                    await connection.OpenAsync();

                    var sql = "SELECT * FROM citta_001 WHERE active_status = 'Y' ORDER BY company_name";
                    var companies = await connection.QueryAsync<Citta001>(sql);

                    _logger.LogDebug("Retrieved {count} active companies from database", companies.Count());
                    return companies;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all companies");
                throw;
            }
        }

        public async Task<Citta001?> GetByCompanyCodeAsync(string company_code)
        {
            try
            {
                var cacheKey = $"Company_{company_code}";

                return await _cache.GetOrCreateAsync(cacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                    using var connection = new SqlConnection(_controlConnectionString);
                    await connection.OpenAsync();

                    var sql = @"
                        SELECT * FROM citta_001 
                        WHERE company_code = @company_code 
                        ";

                    var company = await connection.QueryFirstOrDefaultAsync<Citta001>(sql, new { company_code });

                    if (company == null)
                    {
                        _logger.LogWarning("Company not found or inactive: {company_code}", company_code);
                    }
                    else
                    {
                        _logger.LogDebug("Retrieved company {company_code} from database", company_code);
                    }

                    return company;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting company by code {company_code}", company_code);
                throw;
            }
        }
        private string DecryptDatabasePassword(string encryptedPassword, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedPassword) || string.IsNullOrEmpty(key))
                    return string.Empty;

                return Ccheckg.convert_pass1(encryptedPassword, 1, key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting database password");
                throw;
            }
        }
        public async Task<string?> GetConnectionStringAsync(string company_code)
        {
            try
            {
                var cacheKey = $"ConnectionString_{company_code}";

                return await _cache.GetOrCreateAsync(cacheKey, async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);

                    var company = await GetByCompanyCodeAsync(company_code);
                    if (company == null)
                    {
                        throw new InvalidOperationException($"Company {company_code} not found or inactive");
                    }

                    // Decrypt the database password
                    var decryptedPassword = DecryptDatabasePassword(
                        company.database_password,
                        company.database_key);

                    var builder = new SqlConnectionStringBuilder
                    {
                        DataSource = company.server_name,
                        UserID = company.database_userid,
                        Password = decryptedPassword,
                        InitialCatalog = company.database_name,
                        ConnectTimeout = 30,
                        Encrypt = true,
                        TrustServerCertificate = true,
                        PersistSecurityInfo = false,
                        IntegratedSecurity = false
                    };

                    var connectionString = builder.ToString();
                    _logger.LogDebug("Generated connection string for company {company_code}", company_code);

                    return connectionString;
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting connection string for company {company_code}", company_code);
                throw;
            }
            ;
        }


    }
}