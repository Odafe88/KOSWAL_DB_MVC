using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.utilities;

namespace CITTADB_MVC.services
{
    public interface IPasswordService
    {
        string DecryptControlPassword(string encryptedPassword);
        string DecryptCompanyPassword(string encryptedPassword, string key);
        string EncryptPassword(string plainPassword, string key);
    }
    public class PasswordService : IPasswordService
    {
        private readonly ILogger<PasswordService> _logger;
        private const string ControlKey = "startup";

        public PasswordService(ILogger<PasswordService> logger)
        {
            _logger = logger;
        }
        public string DecryptControlPassword(string encryptedPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedPassword))
                    return string.Empty;

                return Ccheckg.convert_pass1(encryptedPassword, 1, ControlKey);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting control password");
                throw;
            }
        }

        public string DecryptCompanyPassword(string encryptedPassword, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedPassword) || string.IsNullOrEmpty(key))
                    return string.Empty;

                // Company passwords use their own database_key
                return Ccheckg.convert_pass1(encryptedPassword, 1, key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting company password");
                throw;
            }
        }

        public string EncryptPassword(string plainPassword, string key)
        {
            try
            {
                if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(key))
                    return string.Empty;

                return Ccheckg.convert_pass1(plainPassword, 0, key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error encrypting password");
                throw;
            }
        }
    }
}