using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CITTADB_MVC.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Staff Code is required")]
        [StringLength(20, ErrorMessage = "Staff Code cannot exceed 20 characters")]
        public string? staffCode { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Password must be at least 1 character")]
        public string? password { get; set; }

        public string? org_code { get; set; }

        public string? timestamp { get; set; }

    }
    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int AccessTokenExpirationMinutes { get; set; }
        public int RefreshTokenExpirationDays { get; set; }
    }

}