using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace CITTADB_MVC.services
{
    public interface IDbConnectionFactory
    {
        Task<SqlConnection> CreateCompanyConnectionAsync(string companyCode);


    }
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly IControlDbService _controlDbService;
        private readonly ILogger<DbConnectionFactory> _logger;

        public DbConnectionFactory(
            IControlDbService controlDbService,
            ILogger<DbConnectionFactory> logger)
        {
            _controlDbService = controlDbService;
            _logger = logger;
        }

        public async Task<SqlConnection> CreateCompanyConnectionAsync(string companyCode)
        {
            try
            {
                if (string.IsNullOrEmpty(companyCode))
                    throw new ArgumentException("Company code is required", nameof(companyCode));

                _logger.LogDebug("Creating connection for company: {CompanyCode}", companyCode);

                // Get company-specific connection string from control database
                var connectionString = await _controlDbService.GetConnectionStringAsync(companyCode);

                if (string.IsNullOrEmpty(connectionString))
                    throw new InvalidOperationException($"Failed to get connection string for company: {companyCode}");

                return new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create company connection for {CompanyCode}", companyCode);
                throw;
            }
        }


    }

}