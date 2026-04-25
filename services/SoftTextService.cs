using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace CITTADB_MVC.services
{
    public interface ISoftTextConfiguration
    {
        string DataCode { get; }
        string Server { get; }
        string UserId { get; }
        string Database { get; }
        int Timeout { get; }
        string Schema { get; }
        string GetConnectionString();
        string GetDecryptedPassword();
    }
    public class SoftTextService : ISoftTextConfiguration
    {


        private readonly IWebHostEnvironment _env;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<SoftTextService> _logger;

        private string _dataCode = "";
        private string _server = "";
        private string _userId = "";
        private string _encryptedPassword = "";
        private string _database = "";
        private int _timeout = 30;
        private string _schema = "citta";

        public string DataCode => _dataCode;
        public string Server => _server;
        public string UserId => _userId;
        public string Database => _database;
        public int Timeout => _timeout;
        public string Schema => _schema;


        public SoftTextService(
                IWebHostEnvironment env,
                IPasswordService passwordService,
                ILogger<SoftTextService> logger)
        {
            _env = env;
            _passwordService = passwordService;
            _logger = logger;
            LoadConfiguration();
        }
        private void LoadConfiguration()
        {
            try
            {
                var filePath = Path.Combine(_env.ContentRootPath, "Data", "soft.txt");

                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("soft.txt not found at: {FilePath}", filePath);
                    return;
                }

                var lines = File.ReadAllLines(filePath);

                if (lines.Length >= 6)
                {
                    _dataCode = lines[0];
                    _server = lines[1];
                    _userId = lines[2];
                    _encryptedPassword = lines[3];
                    _database = lines[4];

                    if (int.TryParse(lines[5], out int timeout))
                        _timeout = timeout;

                    if (lines.Length >= 7)
                        _schema = lines[6];

                    _logger.LogInformation("Loaded soft.txt configuration for {DataCode}", _dataCode);
                }
                else
                {
                    _logger.LogError("soft.txt has invalid format. Expected 6+ lines, got {LineCount}", lines.Length);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading soft.txt configuration");
            }
        }

        public string GetDecryptedPassword()
        {
            try
            {
                return _passwordService.DecryptControlPassword(_encryptedPassword);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting password from soft.txt");
                return "";
            }
        }

        public string GetConnectionString()
        {
            var password = GetDecryptedPassword();

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = _server,
                UserID = _userId,
                Password = password,
                InitialCatalog = _database,
                ConnectTimeout = _timeout,
                Encrypt = true,
                TrustServerCertificate = true,
                PersistSecurityInfo = false,
                IntegratedSecurity = false
            };

            return builder.ToString();
        }
    }

}