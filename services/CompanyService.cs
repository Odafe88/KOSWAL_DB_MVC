using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using CITTADB_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.services
{
    public interface ICompanyService
    {
        Task EnsureCompanyAsync(string companyCode, string companyName);

       
        Task<List<CompanyModuleDto>> GetCompanyModulesAsync(string companyCode);
        Task UpdateModuleCustomNameAsync(string companyCode, int moduleId, string customName);
        Task RefreshModuleDataAsync(string companyCode, int moduleId);
        Task UpdateModuleSetupAsync(string companyCode, int moduleId, ModuleSetupInputDto dto);
        Task<ModuleDashboardDto> GetDashboardDataByModuleIdAsync(string companyCode, int moduleId);
        Task<ModuleDashboardSetupDto> GetSetupDataByModuleIdAsync(string companyCode, int moduleId);
        Task<int> GetCreatorIdAsync();
    }

    public class CompanyService : ICompanyService
    {
        private readonly DashboardDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IControlDbService _controlDbService;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(DashboardDbContext context, IEmailService emailService, ILogger<CompanyService> logger, IControlDbService controlDbService)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
            _controlDbService = controlDbService;
        }

        public async Task<int> GetCreatorIdAsync()
        {
            var creator = await _context.CreatorPasscodes.FirstOrDefaultAsync();
            return creator?.Id ?? throw new InvalidOperationException("Creator not found");
        }

        public async Task<ModuleDashboardSetupDto> GetSetupDataByModuleIdAsync(string companyCode, int moduleId)
        {
            var cm = await _context.CompanyModules
                .AsNoTracking()
                .Include(cm => cm.Kpis)
                .Include(cm => cm.Charts)
                .Include(cm => cm.Company)
                .FirstOrDefaultAsync(cm => cm.ModuleId == moduleId && cm.Company.CompanyCode == companyCode);

            if (cm == null)
                throw new KeyNotFoundException("Module not found for this company");

            return new ModuleDashboardSetupDto
            {
                ModuleId = cm.ModuleId,
                ModuleName = cm.CustomName,
                Kpis = cm.Kpis.Select(k => new KpiDto
                {
                    Id = k.Id,
                    Name = k.Name,
                    SqlQuery = k.SqlQuery,
                    StartDate = k.StartDate,
                    Format = k.Format,
                    EndDate = k.EndDate
                }).ToList(),
                Charts = cm.Charts.Select(c => new ChartDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ChartType = c.ChartType,
                    SqlQuery = c.SqlQuery,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate
                }).ToList()
            };
        }
        public async Task<ModuleDashboardDto> GetDashboardDataByModuleIdAsync(string companyCode, int moduleId)
        {
            var cm = await _context.CompanyModules
                .AsNoTracking()
                .Include(cm => cm.Kpis)
                .Include(cm => cm.Charts)
                .Include(cm => cm.DashboardData)
                .Include(cm => cm.Company)
                .FirstOrDefaultAsync(cm => cm.ModuleId == moduleId && cm.Company.CompanyCode == companyCode);

            if (cm == null)
                throw new KeyNotFoundException("Module not found for this company");

            return new ModuleDashboardDto
            {
                ModuleId = cm.ModuleId,
                ModuleName = cm.CustomName,
                LastRefresh = cm.LastRefresh,

                Kpis = cm.Kpis.Select(k => new KpiDtoForValues
                {
                    Id = k.Id,
                    Name = k.Name,
                    SqlQuery = k.SqlQuery,
                    StartDate = k.StartDate,
                    EndDate = k.EndDate,
                    Format = k.Format,
                    // Include related DashboardData for this KPI
                    DashboardValues = cm.DashboardData
                        .Where(d => d.KpiId == k.Id)
                        .Select(d => new DashboardValueDto
                        {
                            Id = d.Id,
                            Category = d.Category,
                            Series = d.Series,
                            Value = d.Value,
                            GeneratedAt = d.GeneratedAt
                        }).ToList()
                }).ToList(),
                Charts = cm.Charts.Select(c => new ChartDtoForValues
                {
                    Id = c.Id,
                    Name = c.Name,
                    ChartType = c.ChartType,
                    SqlQuery = c.SqlQuery,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    // Include related DashboardData for this Chart
                    DashboardValues = cm.DashboardData
                        .Where(d => d.ChartId == c.Id)
                        .Select(d => new DashboardValueDto
                        {
                            Id = d.Id,
                            Category = d.Category,
                            Series = d.Series,
                            Value = d.Value,
                            GeneratedAt = d.GeneratedAt
                        }).ToList()
                }).ToList()
            };
        }
        public async Task EnsureCompanyAsync(string companyCode, string companyName)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            //Check if company already exists
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.CompanyCode == companyCode);
            if (company != null)
                return;
            company = new Company
            {
                CompanyCode = companyCode,
                Name = companyName,

            };
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            var modules = await _context.Modules.ToListAsync();
            var companyModules = modules.Select(m => new CompanyModule
            {
                CompanyId = company.Id,
                ModuleId = m.Id,
                CustomName = m.Name,
                IsSetupCompleted = false

            }).ToList();
            _context.CompanyModules.AddRange(companyModules);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

        }

        // public async Task<List<CompanyModule>> GetCompanyModulesAsync(string companyCode)
        // {
        //     var company = await _context.Companies.Include(c => c.CompanyModules).ThenInclude(cm => cm.Module).FirstOrDefaultAsync(c => c.CompanyCode == companyCode);
        //     return company?.CompanyModules.ToList() ?? new List<CompanyModule>();

        // }

      public async Task<List<CompanyModuleDto>> GetCompanyModulesAsync(string companyCode)
{
    return await _context.CompanyModules
        .Where(cm => cm.Company.CompanyCode == companyCode)
        .Select(cm => new CompanyModuleDto
        {
            Id = cm.Id,
            ModuleId = cm.ModuleId,
            CustomName = cm.CustomName,
            IsSetupCompleted = cm.IsSetupCompleted,
            LastRefresh = cm.LastRefresh,
            ModuleName = cm.Module.Name // Include module name if needed
        })
        .ToListAsync();
}


        public async Task RefreshModuleDataAsync(string companyCode, int moduleId)
        {
            var cm = await _context.CompanyModules
                .Include(cm => cm.Kpis)
                .Include(cm => cm.Charts)
                .Include(cm => cm.Company)
                .FirstOrDefaultAsync(cm => cm.ModuleId == moduleId && cm.Company.CompanyCode == companyCode);

            if (cm == null)
                throw new KeyNotFoundException("Module not found for this company");

            var connectionString = await _controlDbService.GetConnectionStringAsync(companyCode);
            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("ERP connection string not found for company");

            // Clear old data for this module
            var oldData = _context.DashboardData.Where(d => d.CompanyModuleId == cm.Id);
            _context.DashboardData.RemoveRange(oldData);
            await _context.SaveChangesAsync();

            var newRows = new List<DashboardData>();

            // --- KPI Loop ---
            foreach (var kpi in cm.Kpis)
            {
                var sql = kpi.SqlQuery.Trim();

                // Append date filter if needed
                // if (!string.IsNullOrEmpty(kpi.DateColumn) && (kpi.StartDate.HasValue || kpi.EndDate.HasValue))
                // {
                //     sql += sql.ToLower().Contains("where") ? " AND 1=1" : " WHERE 1=1";

                //     if (kpi.StartDate.HasValue)
                //     {
                //         sql += kpi.IsDateColumnString
                //             ? $" AND TRY_CONVERT(date, {kpi.DateColumn}, 103) >= '{kpi.StartDate:yyyy-MM-dd}'"
                //             : $" AND {kpi.DateColumn} >= '{kpi.StartDate:yyyy-MM-dd}'";
                //     }

                //     if (kpi.EndDate.HasValue)
                //     {
                //         sql += kpi.IsDateColumnString
                //             ? $" AND TRY_CONVERT(date, {kpi.DateColumn}, 103) <= '{kpi.EndDate:yyyy-MM-dd}'"
                //             : $" AND {kpi.DateColumn} <= '{kpi.EndDate:yyyy-MM-dd}'";
                //     }
                // }

                var results = await ExecuteSqlAsync(sql, connectionString);

                newRows.AddRange(results.Select(r => new DashboardData
                {
                    CompanyModuleId = cm.Id,
                    KpiId = kpi.Id,
                    Category = r.Category,
                    Series = r.Series,
                    Value = r.Value,
                    GeneratedAt = DateTime.UtcNow
                }));
            }

            // --- Chart Loop ---
            foreach (var chart in cm.Charts)
            {
                var sql = chart.SqlQuery.Trim();

                // Append date filter if needed
                // if (!string.IsNullOrEmpty(chart.DateColumn) && (chart.StartDate.HasValue || chart.EndDate.HasValue))
                // {
                //     sql += sql.ToLower().Contains("where") ? " AND 1=1" : " WHERE 1=1";

                //     if (chart.StartDate.HasValue)
                //     {
                //         sql += chart.IsDateColumnString
                //             ? $" AND TRY_CONVERT(date, {chart.DateColumn}, 103) >= '{chart.StartDate:yyyy-MM-dd}'"
                //             : $" AND {chart.DateColumn} >= '{chart.StartDate:yyyy-MM-dd}'";
                //     }

                //     if (chart.EndDate.HasValue)
                //     {
                //         sql += chart.IsDateColumnString
                //             ? $" AND TRY_CONVERT(date, {chart.DateColumn}, 103) <= '{chart.EndDate:yyyy-MM-dd}'"
                //             : $" AND {chart.DateColumn} <= '{chart.EndDate:yyyy-MM-dd}'";
                //     }
                // }

                var results = await ExecuteSqlAsync(sql, connectionString);

                newRows.AddRange(results.Select(r => new DashboardData
                {
                    CompanyModuleId = cm.Id,
                    ChartId = chart.Id,
                    Category = r.Category,
                    Series = r.Series,
                    Value = r.Value,
                    GeneratedAt = DateTime.UtcNow
                }));
            }

            _context.DashboardData.AddRange(newRows);
            await _context.SaveChangesAsync();

            cm.LastRefresh = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        private async Task<List<DynamicQueryResult>> ExecuteSqlAsync(string sql, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return new List<DynamicQueryResult>();

            var options = new DbContextOptionsBuilder<ErpDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            await using var erpContext = new ErpDbContext(options);

            var results = await erpContext.Set<DynamicQueryResult>().FromSqlRaw(sql).ToListAsync();

            return results;
        }


        public async Task UpdateModuleCustomNameAsync(string companyCode, int moduleId, string customName)
        {
            var cm = await _context.CompanyModules.Include(c => c.Company).FirstOrDefaultAsync(x => x.ModuleId == moduleId && x.Company.CompanyCode == companyCode);
            if (cm == null) throw new KeyNotFoundException("Module not found for this company");
            cm.CustomName = customName;
            await _context.SaveChangesAsync();
        }

        public async Task UpdateModuleSetupAsync(string companyCode, int moduleId, ModuleSetupInputDto dto)
        {
            // Load the module with existing KPIs, Charts, and Company
            var cm = await _context.CompanyModules
                .Include(cm => cm.Kpis)
                .Include(cm => cm.Charts)
                .Include(cm => cm.Company)
                .FirstOrDefaultAsync(cm => cm.ModuleId == moduleId && cm.Company.CompanyCode == companyCode);

            if (cm == null)
                throw new KeyNotFoundException("Company module not found");

            // Get existing IDs
            var kpiIds = cm.Kpis.Select(k => k.Id).ToList();
            var chartIds = cm.Charts.Select(c => c.Id).ToList();

            // Use a transaction to ensure all changes succeed or fail together
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1️⃣ Detach tracked KPIs and Charts to prevent EF conflicts
                foreach (var kpi in cm.Kpis.ToList())
                    _context.Entry(kpi).State = EntityState.Detached;

                foreach (var chart in cm.Charts.ToList())
                    _context.Entry(chart).State = EntityState.Detached;

                // 2️⃣ Delete dependent DashboardData for KPIs
                if (kpiIds.Any())
                {
                    await _context.DashboardData
                        .Where(d => d.KpiId.HasValue && kpiIds.Contains(d.KpiId.Value))
                        .ExecuteDeleteAsync();
                }

                // 3️⃣ Delete dependent DashboardData for Charts
                if (chartIds.Any())
                {
                    await _context.DashboardData
                        .Where(d => d.ChartId.HasValue && chartIds.Contains(d.ChartId.Value))
                        .ExecuteDeleteAsync();
                }

                // 4️⃣ Delete old KPIs and Charts
                if (kpiIds.Any())
                {
                    await _context.Kpis
                        .Where(k => kpiIds.Contains(k.Id))
                        .ExecuteDeleteAsync();
                }

                if (chartIds.Any())
                {
                    await _context.Charts
                        .Where(c => chartIds.Contains(c.Id))
                        .ExecuteDeleteAsync();
                }

                // Clear navigation properties to avoid EF tracking issues
                cm.Kpis.Clear();
                cm.Charts.Clear();

                // 5️⃣ Add new KPIs
                foreach (var kpiDto in dto.Kpis)
                {
                    var kpi = new Kpi
                    {
                        Name = kpiDto.Name,
                        SqlQuery = kpiDto.SqlQuery,
                        Format = kpiDto.Format,
                        StartDate = kpiDto.StartDate,
                        EndDate = kpiDto.EndDate,
                        DateColumn = kpiDto.DateColumn,
                        IsDateColumnString = kpiDto.IsDateColumnString,
                        CompanyModuleId = cm.Id
                    };
                    cm.Kpis.Add(kpi);
                }

                // 6️⃣ Add new Charts
                foreach (var chartDto in dto.Charts)
                {
                    var chart = new Chart
                    {
                        Name = chartDto.Name,
                        ChartType = chartDto.ChartType,
                        SqlQuery = chartDto.SqlQuery,
                        StartDate = chartDto.StartDate,
                        EndDate = chartDto.EndDate,
                        DateColumn = chartDto.DateColumn,
                        IsDateColumnString = chartDto.IsDateColumnString,
                        CompanyModuleId = cm.Id
                    };
                    cm.Charts.Add(chart);
                }

                // Mark setup as completed
                cm.IsSetupCompleted = true;

                // Save all changes and commit transaction
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Refresh the module data after setup
                await RefreshModuleDataAsync(companyCode, moduleId);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}