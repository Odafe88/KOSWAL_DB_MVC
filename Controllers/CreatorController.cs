using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Models;
using CITTADB_MVC.services;
using Microsoft.AspNetCore.Mvc;

namespace CITTADB_MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CreatorController : ControllerBase
    {
        private readonly ICreatorService _creatorService;
        public CreatorController(ICreatorService creatorService) { _creatorService = creatorService; }

        [HttpPost("validate-passcode")]
        public async Task<IActionResult> ValidatePasscode([FromBody] ValidatePasscodeRequest request)
        {
            var isValid = await _creatorService.ValidateCreatorPasscodeAsync(request.Passcode);
            return Ok(new { isValid });
        }

        [HttpPost("seed")] public async Task<IActionResult> Seed() { await _creatorService.SeedCreatorAsync(); return Ok(new { success = true }); }
        [HttpPost("modules")] public async Task<IActionResult> AddModule([FromBody] ModuleNameDto dto) { await _creatorService.AddModuleAsync(dto.CustomName); return Ok(new { success = true }); }
        [HttpPost("{creatorId}/send-reset-link")]
        public async Task<IActionResult> SendResetLink(int creatorId)
        {
            await _creatorService.SendPasscodeResetLinkAsync(creatorId);
            return Ok(new { message = "Reset link sent" });
        }
        [HttpPost("reset-passcode")]
        public async Task<IActionResult> ResetPasscode([FromBody] ResetPasscodeRequest request)
        {
            await _creatorService.ResetCreatorPasscodeAsync(request.Token, request.NewPasscode);
            return Ok(new { message = "Passcode reset successfully" });
        }
        [HttpGet("{creatorId}/email-settings/setup")]
        public async Task<IActionResult> GetEmailSettings(int creatorId)
        {
            var settings = await _creatorService.GetCreatorEmailSettingsAsync(creatorId);
            return Ok(settings);
        }
        [HttpPatch("{creatorId}/email-settings")]
        public async Task<IActionResult> UpdateEmailSettings(int creatorId, [FromBody] CreatorEmailSettingsDto dto)
        {
            await _creatorService.UpdateCreatorEmailSettingsAsync(
                creatorId,
                dto.SenderEmail,
                dto.ReceiverEmail,
                dto.SmtpHost,
                dto.SmtpPort,
                dto.SmtpUsername,
                dto.SmtpPassword
            );
            return Ok(new { success = true });
        }
        [HttpGet("modules")]
        public async Task<IActionResult> GetAllModules()
        {
            var modules = await _creatorService.GetAllModulesAsync();
            return Ok(modules);
        }
    }
}