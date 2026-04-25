using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using CITTADB_MVC.Models;
using Microsoft.Data.SqlClient;

namespace CITTADB_MVC.services
{
    public interface IInitDataService
    {
        Task<RepColumn> GetUserInitDataAsync(string user_id, string org_code);
        Task<bool> ExecuteInitLoginAsync(string user_id, string org_code);
        Task<IEnumerable<PubTable>> GetUserErrorsAsync(string user_id, string org_code);
    }
    public class initDataService : IInitDataService
    {
        private readonly IDbConnectionFactory _dbFactory;
        private readonly ILogger<initDataService> _logger;

        public initDataService(IDbConnectionFactory dbFactory, ILogger<initDataService> logger)
        {
            _dbFactory = dbFactory;
            _logger = logger;
        }

        public async Task<RepColumn> GetUserInitDataAsync(string user_id, string org_code)
        {
            try
            {
                if (string.IsNullOrEmpty(org_code))
                {
                    throw new ArgumentException("Organization code is required", nameof(org_code));
                }

                // Use company-specific connection
                using var connection = await _dbFactory.CreateCompanyConnectionAsync(org_code);

                // Dynamic table name based on user_id - need to sanitize
                var sanitizedUserId = SanitizeTableName(user_id);
                var tableName = $"[{sanitizedUserId}init]";

                // Validate table name to prevent SQL injection
                if (!IsValidTableName(tableName))
                {
                    throw new ArgumentException($"Invalid table name: {tableName}");
                }

                var sql = $"SELECT * FROM {tableName}";

                _logger.LogDebug("Getting init data from table {tableName} for user {user_id} in company {org_code}",
                    tableName, user_id, org_code);

                var result = await connection.QueryFirstOrDefaultAsync<RepColumn>(sql);

                if (result == null)
                {
                    _logger.LogWarning("No init data found for user {user_id} in table {tableName}",
                        user_id, tableName);
                }

                return result;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user init data for {user_id} in company {org_code}",
                    user_id, org_code);
                throw;
            }
        }
        public async Task<bool> ExecuteInitLoginAsync(string user_id, string org_code)
        {
            _logger.LogInformation("Skipping heavy init extraction for user {user_id}", user_id);

            return await Task.FromResult(true);

        }
        public async Task<IEnumerable<PubTable>> GetUserErrorsAsync(string user_id, string org_code)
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
                    SELECT * FROM pub_table 
                    WHERE name1 IN ('err1', 'err2') 
                    AND userid = @user_id";

                _logger.LogDebug("Getting user errors for user {user_id} in company {org_code}",
                    user_id, org_code);

                var errors = await connection.QueryAsync<PubTable>(sql, new { user_id });

                _logger.LogDebug("Found {count} errors for user {user_id}", errors.Count(), user_id);

                return errors;
            }
            catch (SqlException sqlEx) when (sqlEx.Message.Contains("Login failed"))
            {
                _logger.LogError(sqlEx, "Database login failed for company {org_code}", org_code);
                throw new InvalidOperationException($"Cannot connect to company database {org_code}", sqlEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user errors for {user_id} in company {org_code}",
                    user_id, org_code);
                throw;
            }
        }
        private string SanitizeTableName(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove potentially dangerous characters
            var sanitized = input.Replace("[", "").Replace("]", "")
                                .Replace("'", "").Replace("\"", "")
                                .Replace(";", "").Replace("--", "")
                                .Replace("/*", "").Replace("*/", "")
                                .Replace("xp_", "").Replace("sp_", "");

            return sanitized;
        }
        private bool IsValidTableName(string tableName)
        {
            if (string.IsNullOrEmpty(tableName))
                return false;

            // Simple validation - table name should start and end with brackets
            return tableName.StartsWith("[") && tableName.EndsWith("]") &&
                   tableName.Length > 2 && // At least one character between brackets
                   !tableName.Contains(" ") && // No spaces
                   !tableName.Contains(";"); // No SQL injection attempts
        }

    }
}