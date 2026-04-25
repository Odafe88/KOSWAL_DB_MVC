namespace CittaDBBlazor.Models
{
    public class HeaderLockViewModel
    {
        public string? CompanyCode { get; set; }
        public string? Passcode { get; set; }
        public string? Email { get; set; }
        public bool IsValidated { get; set; }
        public string? SuccessMessage { get; set; }
    }
}