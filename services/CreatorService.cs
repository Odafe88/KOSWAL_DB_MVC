using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using CITTADB_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.services
{
    public interface ICreatorService
    {
        Task AddModuleAsync(string moduleName);
        Task<CreatorEmailSettingsDto> GetCreatorEmailSettingsAsync(int creatorId);
        Task SeedCreatorAsync();
        Task<List<ModuleDto>> GetAllModulesAsync();
        Task SendPasscodeResetLinkAsync(int creatorId);
        Task UpdateCreatorEmailSettingsAsync(int creatorId, string senderEmail, string receiverEmail, string smtpHost, int smtpPort, string smtpUsername, string smtpPassword);
        Task<bool> ValidateCreatorPasscodeAsync(string passcode);
        Task ResetCreatorPasscodeAsync(string token, string newPasscode);
    }
    public class CreatorService : ICreatorService
    {
        private readonly DashboardDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ICompanyService _companyService;

        public CreatorService(DashboardDbContext context, IEmailService emailService, ICompanyService companyService)
        {
            _context = context;
            _emailService = emailService;
            _companyService = companyService;
        }
        public async Task<CreatorEmailSettingsDto> GetCreatorEmailSettingsAsync(int creatorId)
        {
            var creator = await _context.CreatorPasscodes
                .FirstOrDefaultAsync(c => c.Id == creatorId);

            if (creator == null)
                throw new KeyNotFoundException("Creator not found");

            return new CreatorEmailSettingsDto
            {
                SenderEmail = creator.SenderEmail,
                ReceiverEmail = creator.ReceiverEmail,
                SmtpHost = creator.SmtpHost,
                SmtpPort = creator.SmtpPort,
                SmtpUsername = creator.SmtpUsername,
                SmtpPassword = creator.SmtpPassword
            };
        }
        public async Task<bool> ValidateCreatorPasscodeAsync(string passcode)
        {
            var creator = await _context.CreatorPasscodes.FirstAsync();
            if (creator == null) throw new KeyNotFoundException("Creator not found");

            // Compare using BCrypt
            return BCrypt.Net.BCrypt.Verify(passcode, creator.PasscodeHash);
        }
        public async Task ResetCreatorPasscodeAsync(string token, string newPasscode)
        {
            var resetToken = await _context.PasscodeResetTokens
                .FirstOrDefaultAsync(t => t.Token == token && t.CreatorId != null);

            if (resetToken == null || resetToken.Expiry < DateTime.UtcNow)
                throw new InvalidOperationException("Invalid or expired reset token");

            var creator = await _context.CreatorPasscodes.FirstOrDefaultAsync(c => c.Id == resetToken.CreatorId);
            if (creator == null)
                throw new KeyNotFoundException("Creator not found");

            creator.PasscodeHash = BCrypt.Net.BCrypt.HashPassword(newPasscode);

            _context.PasscodeResetTokens.Remove(resetToken);

            await _context.SaveChangesAsync();
        }
        public async Task<List<ModuleDto>> GetAllModulesAsync()
        {
            var modules = await _context.Modules
                .Select(m => new ModuleDto
                {
                    Id = m.Id,
                    Name = m.Name
                })
                .ToListAsync();

            return modules;
        }
        public async Task UpdateCreatorEmailSettingsAsync(int creatorId, string senderEmail, string receiverEmail, string smtpHost, int smtpPort, string smtpUsername, string smtpPassword)
        {
            var creator = await _context.CreatorPasscodes.FirstOrDefaultAsync(c => c.Id == creatorId);
            if (creator == null) throw new KeyNotFoundException("Creator not found");

            creator.SenderEmail = senderEmail;
            creator.ReceiverEmail = receiverEmail;
            creator.SmtpHost = smtpHost;
            creator.SmtpPort = smtpPort;
            creator.SmtpUsername = smtpUsername;
            creator.SmtpPassword = smtpPassword;

            await _context.SaveChangesAsync();
        }
        public async Task AddModuleAsync(string moduleName)
        {
            moduleName = moduleName.Trim();

            var existingModule = await _context.Modules
        .FirstOrDefaultAsync(m => m.Name.ToLower() == moduleName.ToLower());

            if (existingModule != null)
            {
                throw new InvalidOperationException($"Module '{moduleName}' already exists.");
            }
            var module = new Module { Name = moduleName };
            _context.Modules.Add(module);
            await _context.SaveChangesAsync();
            var companies = await _context.Companies.ToListAsync();
            foreach (var company in companies)
            {
                // Only add if the company doesn’t already have it
                if (!company.CompanyModules.Any(cm => cm.ModuleId == module.Id))
                {
                    var companyModule = new CompanyModule
                    {
                        CompanyId = company.Id,
                        ModuleId = module.Id,
                        CustomName = module.Name,
                        IsSetupCompleted = false
                    };

                    _context.CompanyModules.Add(companyModule);
                }
            }
            await _context.SaveChangesAsync();
        }


        public async Task SeedCreatorAsync()
        {
            if (!await _context.CreatorPasscodes.AnyAsync())
            {
                _context.CreatorPasscodes.Add(new CreatorPasscode
                {
                    PasscodeHash = BCrypt.Net.BCrypt.HashPassword("Citta123*"),
                    SenderEmail = "info1@cittanuvola.com",
                    ReceiverEmail = "oladejiomolabake14@gmail.com",
                    SmtpHost = "mail.cittanuvola.com",
                    SmtpPort = 587,
                    SmtpUsername = "info1@cittanuvola.com",
                    SmtpPassword = "Info24Citta$"
                });
                await _context.SaveChangesAsync();
            }
        }

        public async Task SendPasscodeResetLinkAsync(int creatorId)
        {
            var creator = await _context.CreatorPasscodes.FirstOrDefaultAsync(c => c.Id == creatorId);
            if (creator == null) throw new KeyNotFoundException("Creator not found");

            var token = Guid.NewGuid().ToString();
            _context.PasscodeResetTokens.Add(new PasscodeResetToken
            {
                CreatorId = creator.Id,
                Token = token,
                Expiry = DateTime.UtcNow.AddHours(1)
            });
            await _context.SaveChangesAsync();

            var resetLink = $"http://localhost:5173/creator/reset-passcode?token={token}";
            await _emailService.SendEmailAsync(creator.ReceiverEmail, "Reset your passcode", resetLink, creator.Id);
        }


    }
}