using Microsoft.AspNetCore.Mvc;
using CITTADB_MVC.Models;
using CITTADB_MVC.services;

namespace CITTADB_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ICompanyService _companyService;

        public AccountController(IAuthService authService, ICompanyService companyService)
        {
            _authService = authService;
            _companyService = companyService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _authService.AuthenticateAsync(model);

                if (result.success)
                {
                    // Store in session
                    HttpContext.Session.SetString("access_token",  result.token?.access_token  ?? "");
                    HttpContext.Session.SetString("company_code",  result.company?.company_code ?? "");
                    HttpContext.Session.SetString("company_name",  result.company?.company_name ?? "");

                    var companyCode = model.org_code;

                    await _companyService.EnsureCompanyAsync(companyCode, result.company?.company_name ?? companyCode);

                    var modules = await _companyService.GetCompanyModulesAsync(companyCode);

                    if (modules != null && modules.Any())
                    {
                        var firstModule = modules.First();

                        if (firstModule.IsSetupCompleted)
                        {
                            return RedirectToAction("Index", "Dashboard", new
                            {
                                companyCode = companyCode,
                                moduleId    = firstModule.ModuleId
                            });
                        }
                        else
                        {
                            return RedirectToAction("Setup", "Dashboard", new
                            {
                                companyCode = companyCode,
                                moduleId    = firstModule.ModuleId
                            });
                        }
                    }
                    else
                    {
                        return RedirectToAction("NoModules", "Dashboard");
                    }
                }
                else
                {
                    ModelState.AddModelError("", result.message ?? "Login failed.");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}


// using Microsoft.AspNetCore.Mvc;
// using CITTADB_MVC.Models;
// using CITTADB_MVC.services;

// namespace CITTADB_MVC.Controllers
// {
//     public class AccountController : Controller
//     {
//         private readonly IAuthService _authService;
//         private readonly ICompanyService _companyService;

//         public AccountController(IAuthService authService, ICompanyService companyService)
//         {
//             _authService = authService;
//             _companyService = companyService;
//         }

//         [HttpGet]
//         public IActionResult Login()
//         {
//             return View();
//         }

//         [HttpPost]
//         public async Task<IActionResult> Login(LoginRequest model)
//         {
//             if (!ModelState.IsValid)
//             {
//                 return View(model);
//             }

//             try
//             {
//                 var result = await _authService.AuthenticateAsync(model);
//                 if (result.success)
//                 {
//                     // Store in session
//                     HttpContext.Session.SetString("access_token", result.token?.access_token ?? "");
//                     HttpContext.Session.SetString("company_code", result.company?.company_code ?? "");
//                     HttpContext.Session.SetString("company_name", result.company?.company_name ?? "");

//                     var modules = await _companyService.GetCompanyModulesAsync(model.org_code);
//                     if (modules != null && modules.Any())
//                     {
//                         var firstModule = modules.First();
//                         if (firstModule.IsSetupCompleted)
//                         {
//                             return RedirectToAction("Index", "Dashboard", new { moduleId = firstModule.ModuleId });
//                         }
//                         else
//                         {
//                             return RedirectToAction("Setup", "Dashboard", new { moduleId = firstModule.ModuleId });
//                         }
//                     }
//                     else
//                     {
//                         return RedirectToAction("NoModules", "Dashboard");
//                     }
//                 }
//                 else
//                 {
//                     ModelState.AddModelError("", result.message);
//                     return View(model);
//                 }
//             }
//             catch (Exception ex)
//             {
//                 ModelState.AddModelError("", "An error occurred during login.");
//                 return View(model);
//             }
//         }
//     }
// }