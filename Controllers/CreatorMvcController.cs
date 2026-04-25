using Microsoft.AspNetCore.Mvc;
using CITTADB_MVC.services;
using CITTADB_MVC.Models;

namespace CITTADB_MVC.Controllers
{
    public class CreatorMvcController : Controller
    {
        private readonly ICreatorService _creatorService;

        public CreatorMvcController(ICreatorService creatorService)
        {
            _creatorService = creatorService;
        }

        [HttpGet("creator")]
        public IActionResult Login()
        {
            return View("Login");
        }

        [HttpPost("creator")]
        public async Task<IActionResult> Login(string passcode)
        {
            if (string.IsNullOrWhiteSpace(passcode))
            {
                ModelState.AddModelError("", "Passcode is required");
                return View("Login");
            }

            var result = await _creatorService.ValidateCreatorPasscodeAsync(passcode);
            if (result)
            {
                HttpContext.Session.SetString("creatorAuthenticated", "true");
                return RedirectToAction("Setup");
            }

            ModelState.AddModelError("", "Invalid passcode");
            return View("Login");
        }

        [HttpGet("creator/setup")]
        public async Task<IActionResult> Setup()
        {
            if (HttpContext.Session.GetString("creatorAuthenticated") != "true")
            {
                return RedirectToAction("Login");
            }

            // Load modules and email settings
            var modules = await _creatorService.GetAllModulesAsync();
            var emailSettings = await _creatorService.GetCreatorEmailSettingsAsync(1); // Assume creatorId 1

            ViewBag.Modules = modules;
            ViewBag.EmailSettings = emailSettings;

            return View("Setup");
        }

        [HttpPost("creator/setup")]
        public async Task<IActionResult> Setup(string action, string newModule, string senderEmail, string receiverEmail, string smtpHost, int smtpPort, string smtpUsername, string smtpPassword)
        {
            if (HttpContext.Session.GetString("creatorAuthenticated") != "true")
            {
                return RedirectToAction("Login");
            }

            if (action == "addModule" && !string.IsNullOrWhiteSpace(newModule))
            {
                await _creatorService.AddModuleAsync(newModule);
            }
            else if (action == "updateEmail")
            {
                await _creatorService.UpdateCreatorEmailSettingsAsync(1, senderEmail, receiverEmail, smtpHost, smtpPort, smtpUsername, smtpPassword);
            }

            return RedirectToAction("Setup");
        }

        [HttpGet("creator/reset-passcode")]
        public IActionResult ResetPasscode(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Invalid or missing reset token";
                return View("ResetPasscode");
            }

            ViewBag.Token = token;
            return View("ResetPasscode");
        }

        [HttpPost("creator/reset-passcode")]
        public async Task<IActionResult> ResetPasscode(string token, string newPasscode, string confirmPasscode)
        {
            if (newPasscode != confirmPasscode)
            {
                ModelState.AddModelError("", "Passcodes do not match");
                return View("ResetPasscode");
            }

            // Validate strength

            await _creatorService.ResetCreatorPasscodeAsync(token, newPasscode);
            ViewBag.Success = "Passcode reset successfully!";
            return RedirectToAction("Login");
        }
    }
}