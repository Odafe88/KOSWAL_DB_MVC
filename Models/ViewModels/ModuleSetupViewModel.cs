using System.ComponentModel.DataAnnotations;

namespace CITTADB_MVC.Models.ViewModels;

public class ModuleSetupViewModel
{
    public int ModuleId { get; set; }

    public List<KpiSetup> Kpis { get; set; } = new();
    public List<ChartSetup> Charts { get; set; } = new();
}

public class KpiSetup
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string SqlQuery { get; set; } = string.Empty;
    // Add date fields if needed
}

public class ChartSetup
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string ChartType { get; set; } = string.Empty;
    [Required]
    public string SqlQuery { get; set; } = string.Empty;
    // Add date fields if needed
}