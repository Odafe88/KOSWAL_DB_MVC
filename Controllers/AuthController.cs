using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using CITTADB_MVC.Models;
using CITTADB_MVC.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pos_backend.Exceptions;

namespace CITTADB_MVC.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ICompanyService _companyService;
        private readonly DashboardDbContext _context;
        private readonly ILogger<AuthController> _logger;
        public AuthController(
                    IAuthService authService,
                    ICompanyService companyService,
                    DashboardDbContext context,
                    ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
            _companyService = companyService;
            _context = context;
        }
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<TokenResponse>>> Refresh([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.refreshToken))
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        success = false,
                        message = "Refresh token is required"
                    });
                }

                var result = await _authService.RefreshTokenAsync(request.refreshToken);

                return Ok(new ApiResponse<TokenResponse>
                {
                    success = true,
                    message = "Token refreshed successfully",
                    data = result
                });
            }
            catch (AuthenticationException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new ApiResponse<object>
                {
                    success = false,
                    message = "Internal server error"
                });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
        {
            try
            {
                // Validate model
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        success = false,
                        message = "Invalid request data",
                        data = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                    });
                }

                _logger.LogInformation("Login attempt for user: {username}, org: {org_code}",
                    request.staffCode, request.org_code);

                var authResult = await _authService.AuthenticateAsync(request);
                if (authResult.company != null)
                {
                    await _companyService.EnsureCompanyAsync(
                        authResult.company.company_code!,
                        authResult.company.company_name!
                    );

                }
                _logger.LogInformation("User {UserId} logged in successfully", authResult.user?.user_id);
                var company = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CompanyCode == authResult.company.company_code);

                return Ok(new ApiResponse<LoginResponse>
                {
                    success = true,
                    message = "Login successful",
                    data = authResult
                });
            }
            catch (AuthenticationException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (AccountLockedException ex)
            {
                return StatusCode(423, new ApiResponse<object> // 423 Locked
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {staffCode}", request.staffCode);
                return StatusCode(500, new ApiResponse<object>
                {
                    success = false,
                    message = "Internal server error",
                    data = new { error = ex.Message }
                });
            }
        }

    }

    public class ApiResponse<T>
    {
        public bool success { get; set; }
        public string? message { get; set; }
        public T? data { get; set; }
    }
}