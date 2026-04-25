using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.services
{
    public class AutoRefreshService : IHostedService, IDisposable
    {

        private readonly ILogger<AutoRefreshService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private Timer _timer;
        public AutoRefreshService(ILogger<AutoRefreshService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }
        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Auto-refresh service started.");

            // Run every hour
            _timer = new Timer(async _ => await DoWorkAsync(), null, TimeSpan.Zero, TimeSpan.FromHours(1));

            return Task.CompletedTask;
        }
        private async Task DoWorkAsync()
        {
            try
            {
                // Use a scoped service provider to get DbContext & CompanyService
                using var scope = _serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<DashboardDbContext>();
                var companyService = scope.ServiceProvider.GetRequiredService<ICompanyService>();

                // Get all modules for all companies
                var modules = await context.CompanyModules
                    .Include(cm => cm.Company)
                    .ToListAsync();

                foreach (var module in modules)
                {
                    // Skip if last refresh is less than 1 hour ago
                    if (module.LastRefresh.HasValue && module.LastRefresh.Value.AddHours(1) > DateTime.UtcNow)
                    {
                        _logger.LogInformation($"Skipping {module.CustomName} ({module.Company.CompanyCode}) - refreshed recently.");
                        continue;
                    }

                    _logger.LogInformation($"Refreshing {module.CustomName} ({module.Company.CompanyCode})...");
                    try
                    {
                        await companyService.RefreshModuleDataAsync(module.Company.CompanyCode, module.ModuleId);
                        _logger.LogInformation($"Refreshed {module.CustomName} ({module.Company.CompanyCode}) successfully.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Failed to refresh {module.CustomName} ({module.Company.CompanyCode}).");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AutoRefreshService.DoWorkAsync");
            }
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Auto-refresh service stopping.");
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }
        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}