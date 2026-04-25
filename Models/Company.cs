using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.Models
{
    public class Module
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<CompanyModule> CompanyModules { get; set; } = new List<CompanyModule>();
    }
public class CompanyModuleDto
{
    public int Id { get; set; }
    public int ModuleId { get; set; }
    public string CustomName { get; set; }
    public bool IsSetupCompleted { get; set; }
    public DateTime? LastRefresh { get; set; }
    public string ModuleName { get; set; }
}
    public class CompanyModule
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
        public string? CustomName { get; set; }
        public DateTime? LastRefresh { get; set; }

        public bool IsSetupCompleted { get; set; }

        public ICollection<Kpi> Kpis { get; set; } = new List<Kpi>();
        public ICollection<Chart> Charts { get; set; } = new List<Chart>();
        public ICollection<DashboardData> DashboardData { get; set; } = new List<DashboardData>();
    }

    // public class CompanyModuleDto
    // {
    //     public int Id { get; set; }
    //     public int ModuleId { get; set; }
    //     public string Name { get; set; }
    //     public string CustomName { get; set; }
    //     public bool IsSetupCompleted { get; set; }
    // }

    public class Company
    {
        public int Id { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<CompanyModule> CompanyModules { get; set; } = new List<CompanyModule>();
    }


    public class Kpi
    {
        public int Id { get; set; }
        public int CompanyModuleId { get; set; }
        public CompanyModule CompanyModule { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string SqlQuery { get; set; } = string.Empty;
        public KpiFormat Format { get; set; } = KpiFormat.Number;
        public string? DateColumn { get; set; } = string.Empty;
        public bool IsDateColumnString { get; set; } = false;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ICollection<DashboardData> DashboardData { get; set; } = new List<DashboardData>();

    }


    public class Chart
    {
        public int Id { get; set; }
        public int CompanyModuleId { get; set; }
        public CompanyModule CompanyModule { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public ChartType ChartType { get; set; }
        public string SqlQuery { get; set; } = string.Empty;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? DateColumn { get; set; } = string.Empty;
        public bool IsDateColumnString { get; set; } = false;
        public ICollection<DashboardData> DashboardData { get; set; } = new List<DashboardData>();

    }
    public enum KpiFormat
    {
        Number = 1,
        Currency = 2,
        Percentage = 3
    }
    public enum ChartType
    {
        // Basic Charts
        Pie = 1,
        Bar = 2,
        Line = 3,
        Donut = 4,

        // New Charts
        Radar = 5,
        PolarArea = 6,
        Bubble = 7,
        Scatter = 8,
        StackedBar = 9,
        HorizontalBar = 10,
        Area = 11,
        MultiLine = 12
    }
    public class CreatorPasscode
    {
        public int Id { get; set; }
        public string PasscodeHash { get; set; } = string.Empty;

        public string SenderEmail { get; set; } = string.Empty;   // "From" email for SMTP
        public string ReceiverEmail { get; set; } = string.Empty; // Default recipient for reset links

        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
    }
    public class DashboardData
    {
        public int Id { get; set; }

        public int CompanyModuleId { get; set; }

        public CompanyModule CompanyModule { get; set; } = null!;

        public int? KpiId { get; set; }

        public Kpi? Kpi { get; set; }

        public int? ChartId { get; set; }

        public Chart? Chart { get; set; }

        // Used for chart categories (e.g Branch, Month etc)
        public string? Category { get; set; }

        // Used for series charts
        public string? Series { get; set; }

        public decimal Value { get; set; }

        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }
    public class PasscodeResetToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public int? CompanyId { get; set; }
        public Company? Company { get; set; }
        public int? CreatorId { get; set; }
        public CreatorPasscode? Creator { get; set; }
        public DateTime Expiry { get; set; }
    }
    public class ModuleNameDto { public string CustomName { get; set; } = string.Empty; }
    public class ModuleSetupDto { public List<Kpi> Kpis { get; set; } = new List<Kpi>(); public List<Chart> Charts { get; set; } = new List<Chart>(); }

    public class KpiInputDto
    {
        public string Name { get; set; } = string.Empty;
        public string SqlQuery { get; set; } = string.Empty;
        public string? DateColumn { get; set; }
        public bool IsDateColumnString { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public KpiFormat Format { get; set; } = KpiFormat.Number;
    }

    public class ChartInputDto
    {
        public string Name { get; set; } = string.Empty;
        public ChartType ChartType { get; set; }
        public string SqlQuery { get; set; } = string.Empty;
        public string? DateColumn { get; set; }
        public bool IsDateColumnString { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ModuleSetupInputDto
    {
        public List<KpiInputDto> Kpis { get; set; } = new();
        public List<ChartInputDto> Charts { get; set; } = new();
    }
    public class CreatorEmailSettingsDto
    {
        public string SenderEmail { get; set; } = string.Empty;
        public string ReceiverEmail { get; set; } = string.Empty;
        public string SmtpHost { get; set; } = string.Empty;
        public int SmtpPort { get; set; } = 587;
        public string SmtpUsername { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
    }

    public class ModuleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ModuleDashboardSetupDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public List<KpiDto> Kpis { get; set; } = new();
        public List<ChartDto> Charts { get; set; } = new();
    }

    public class KpiDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SqlQuery { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public KpiFormat Format { get; set; }
    }

    public class ChartDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ChartType ChartType { get; set; }
        public string SqlQuery { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class ModuleDashboardDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public DateTime? LastRefresh { get; set; }
        public List<KpiDtoForValues> Kpis { get; set; } = new();
        public List<ChartDtoForValues> Charts { get; set; } = new();
    }

    public class KpiDtoForValues
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SqlQuery { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public KpiFormat Format { get; set; }

        public List<DashboardValueDto> DashboardValues { get; set; } = new();
    }

    public class ChartDtoForValues
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ChartType ChartType { get; set; }
        public string SqlQuery { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<DashboardValueDto> DashboardValues { get; set; } = new();
    }

    public class DashboardValueDto
    {
        public int Id { get; set; }
        public string? Category { get; set; }
        public string? Series { get; set; }
        public decimal Value { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
    public class ValidatePasscodeRequest
    {
        public int CreatorId { get; set; }
        public string Passcode { get; set; } = null!;
    }

    public class ResetPasscodeRequest
    {
        public string Token { get; set; } = null!;
        public string NewPasscode { get; set; } = null!;
    }
    [Keyless]
    public class DynamicQueryResult
    {
        public string? Category { get; set; }
        public string? Series { get; set; }
        public decimal Value { get; set; }
    }
    public class TokenResponse
    {
        public string access_token { get; set; } = string.Empty;
        public string refresh_token { get; set; } = string.Empty;
        public DateTime expires { get; set; }
        public string token_type { get; set; } = "Bearer";
    }
    public class RefreshTokenRequest
    {
        public string refreshToken { get; set; } = string.Empty;
    }
    public class QueryTestRequest
    {
        public string SqlQuery { get; set; }
    }
}