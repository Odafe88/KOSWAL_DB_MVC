using Microsoft.AspNetCore.Mvc;
using CITTADB_MVC.Models.ViewModels;
using CITTADB_MVC.Models;
using CITTADB_MVC.services;
using System.Text.Json;

namespace CITTADB_MVC.Controllers;

public class DashboardController : Controller
{
    private readonly ICompanyService _companyService;

    public DashboardController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string companyCode, int moduleId)
    {
        if (string.IsNullOrEmpty(companyCode))
        {
            // Try to get from session as fallback
            companyCode = HttpContext.Session.GetString("company_code");
            if (string.IsNullOrEmpty(companyCode))
            {
                return RedirectToAction("Login", "Account");
            }
        }

        var data = await _companyService.GetDashboardDataByModuleIdAsync(companyCode, moduleId);

        // Ensure 5 KPIs and 10 charts
        while (data.Kpis.Count < 5)
        {
            data.Kpis.Add(new KpiDtoForValues { Name = "", DashboardValues = new List<DashboardValueDto>() });
        }
        while (data.Charts.Count < 10)
        {
            data.Charts.Add(new ChartDtoForValues { Name = "", ChartType = ChartType.Bar, DashboardValues = new List<DashboardValueDto>() });
        }

        ViewBag.ChartsJson = JsonSerializer.Serialize(data.Charts.Select(c => new
        {
            c.Name,
            chartType = c.ChartType.ToString().ToLower(),
            labels = c.DashboardValues.Select(v => v.Category ?? v.Id.ToString()).ToList(),
            data = c.DashboardValues.Select(v => (double)v.Value).ToList()
        }));

        return View(data);
    }

    [HttpGet]
    public async Task<IActionResult> Setup(string companyCode, int moduleId)
    {
        if (string.IsNullOrEmpty(companyCode))
        {
            companyCode = HttpContext.Session.GetString("company_code");
            if (string.IsNullOrEmpty(companyCode))
            {
                return RedirectToAction("Login", "Account");
            }
        }

        var moduleData = await _companyService.GetSetupDataByModuleIdAsync(companyCode, moduleId);

        var viewModel = new ModuleSetupViewModel
        {
            ModuleId = moduleId,
            Kpis = moduleData.Kpis.Select(k => new KpiSetup { Name = k.Name, SqlQuery = k.SqlQuery }).ToList(),
            Charts = moduleData.Charts.Select(c => new ChartSetup { Name = c.Name, ChartType = c.ChartType.ToString(), SqlQuery = c.SqlQuery }).ToList()
        };

        while (viewModel.Kpis.Count < 5)
        {
            viewModel.Kpis.Add(new KpiSetup());
        }
        while (viewModel.Charts.Count < 10)
        {
            viewModel.Charts.Add(new ChartSetup());
        }

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult NoModules()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SaveSetup(string companyCode, ModuleSetupViewModel model)
    {
        if (string.IsNullOrEmpty(companyCode))
        {
            companyCode = HttpContext.Session.GetString("company_code");
            if (string.IsNullOrEmpty(companyCode))
            {
                return RedirectToAction("Login", "Account");
            }
        }

        var dto = new ModuleSetupInputDto
        {
            Kpis = model.Kpis.Where(k => !string.IsNullOrWhiteSpace(k.Name) && !string.IsNullOrWhiteSpace(k.SqlQuery)).Select(k => new KpiInputDto
            {
                Name = k.Name,
                SqlQuery = k.SqlQuery,
                Format = KpiFormat.Number
            }).ToList(),
            Charts = model.Charts.Where(c => !string.IsNullOrWhiteSpace(c.Name) && !string.IsNullOrWhiteSpace(c.SqlQuery)).Select(c => new ChartInputDto
            {
                Name = c.Name,
                ChartType = Enum.Parse<ChartType>(c.ChartType),
                SqlQuery = c.SqlQuery
            }).ToList()
        };

        await _companyService.UpdateModuleSetupAsync(companyCode, model.ModuleId, dto);

        return RedirectToAction("Index", new { companyCode = companyCode, moduleId = model.ModuleId });
    }
}