using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using CITTADB_MVC.Models;
using CITTADB_MVC.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly IEmailService _emailService;
        private readonly IControlDbService _controlDbService;
        private readonly ILogger<CompanyController> _logger;
        private readonly DashboardDbContext _context;

        public CompanyController(
            ICompanyService companyService,
            IControlDbService controlDbService,
            IEmailService emailService,
            ILogger<CompanyController> logger,

DashboardDbContext context
            )
        {
            _companyService = companyService;
            _emailService = emailService;
            _controlDbService = controlDbService;
            _logger = logger;
            _context = context;
        }

        [HttpGet("{code}/modules")] public async Task<IActionResult> GetModules(string code) => Ok(await _companyService.GetCompanyModulesAsync(code));
        [HttpPatch("{code}/modules/{moduleId}")] public async Task<IActionResult> UpdateModuleName(string code, int moduleId, [FromBody] ModuleNameDto dto) { await _companyService.UpdateModuleCustomNameAsync(code, moduleId, dto.CustomName); return Ok(new { success = true }); }
        [HttpPut("{code}/modules/{moduleId}/setup")]
        public async Task<IActionResult> UpdateModuleSetup(string code, int moduleId, [FromBody] ModuleSetupInputDto dto)
        {
            await _companyService.UpdateModuleSetupAsync(code, moduleId, dto);
            return Ok(new { success = true });
        }
        [HttpPost("{code}/modules/{moduleId}/refresh")]
        public async Task<IActionResult> RefreshModuleData(string code, int moduleId)
        {
            await _companyService.RefreshModuleDataAsync(code, moduleId);
            return Ok(new { success = true });
        }


        [HttpGet("{companyCode}/modules/{moduleId}/dashboard")]
        public async Task<IActionResult> GetDashboardData(string companyCode, int moduleId)
        {
            var dashboardData = await _companyService.GetDashboardDataByModuleIdAsync(companyCode, moduleId);
            return Ok(dashboardData);
        }
        [HttpGet("{companyCode}/modules/{moduleId}/setup")]
        public async Task<IActionResult> GetModuleSetupData(string companyCode, int moduleId)
        {
            var setupData = await _companyService.GetSetupDataByModuleIdAsync(companyCode, moduleId);
            return Ok(setupData);
        }
        [HttpPost("{code}/query-test")]
        public async Task<IActionResult> TestQuery(string code, [FromBody] QueryTestRequest dto)
        {
            try
            {
                var connectionString = await _controlDbService.GetConnectionStringAsync(code);

                if (string.IsNullOrEmpty(connectionString))
                    return BadRequest("ERP connection not found");

                var options = new DbContextOptionsBuilder<ErpDbContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                await using var erpContext = new ErpDbContext(options);

                var results = await erpContext.Set<DynamicQueryResult>()
                    .FromSqlRaw(dto.SqlQuery)
                    .Take(20)
                    .ToListAsync();

                return Ok(results);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}