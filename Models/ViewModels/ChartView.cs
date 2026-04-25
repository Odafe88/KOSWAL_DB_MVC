using CITTADB_MVC.Models.Enums;

namespace CITTADB_MVC.Models.ViewModels;

public class ChartViewModel
{
    public ChartType ChartType { get; set; }
    public List<ChartDataItem> Data { get; set; } = new();
}

public class ChartDataItem
{
    public string Category { get; set; } = "";
    public decimal Value { get; set; }
    public string? Series { get; set; }
}