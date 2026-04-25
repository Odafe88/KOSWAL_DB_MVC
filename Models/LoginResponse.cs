using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CITTADB_MVC.Models
{
    public class LoginResponse
    {
        public bool success { get; set; }
        public string? message { get; set; }
        public UserInfo? user { get; set; }
        public CompanyInfo? company { get; set; }
        public SessionInfo? session { get; set; }
        public PasswordPolicy? policy { get; set; }
        public DateTime expires { get; set; }
        public string? refresh_token { get; set; }
        public TokenResponse? token { get; set; }
        public bool companySetupComplete { get; set; }
    }
    public class UserInfo
    {
        public string? user_id { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? user_type { get; set; }
        public bool requires_password_change { get; set; }
        public DateTime? last_login { get; set; }
        public bool is_locked { get; set; }
        public DateTime? locked_until { get; set; }
        public string? branch_code { get; set; }
        public string? user_group { get; set; }
        public string? time_zone { get; set; }
        public string? base_currency { get; set; }
        public string? printer_code { get; set; }
        public bool self_access { get; set; }
        public string? warehouse_code { get; set; }
        public bool mass_approval { get; set; }
        public string? register_code { get; set; } // Add this
        public string? register_name { get; set; } // Add this
        public List<string>? operands { get; set; }

    }
    public class CompanyInfo
    {
        public string? company_code { get; set; }
        public string? company_name { get; set; }
        public string? database_code { get; set; }
        public string? base_currency { get; set; }
        public string? base_currency_description { get; set; }
        public bool multi_currency_enabled { get; set; }
        public bool approval_enabled { get; set; }
        public string? time_zone { get; set; }
        public string? branch_label { get; set; }
        public string? server_name { get; set; }
        public string? database_name { get; set; }
        public bool exchange_editable { get; set; }
        public bool price_editable { get; set; }
        public string? branch_option { get; set; }
        public bool mail_flag { get; set; }
        public string? active_status { get; set; }
        public DateTime? created_date { get; set; }
    }

    public class SessionInfo
    {
        public string? session_id { get; set; }
        public DateTime created_at { get; set; }
        public DateTime expires_at { get; set; }
        public string? user_id { get; set; }
        public string? company_code { get; set; }
    }

    public class PasswordPolicy
    {
        public int minimum_length { get; set; }
        public bool require_uppercase { get; set; }
        public bool require_lowercase { get; set; }
        public bool require_numbers { get; set; }
        public bool require_special_characters { get; set; }
        public bool prevent_sequential_chars { get; set; }
        public int password_history_count { get; set; }
        public bool require_security_question { get; set; }
        public bool security_question_enabled { get; set; }
    }
}