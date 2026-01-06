using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Application.Dependency.Service;
using EPICS.Server.Application.DTO.LoginRequest;
using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IAuthService _authService;

        private readonly IJwtService _jwtService;

        private readonly ILogger<LoginController> _logger;

        public LoginController(IAuthService authService, IJwtService jwtService, ILogger<LoginController> logger)
        {
            _authService = authService;
            _jwtService = jwtService;
            _logger = logger;
        }

        //[HttpPost]
        //public async Task<IActionResult> Login([FromBody] LoginRequest request)
        //{
        //    try
        //    {
        //        var response = await _authService.LoginAsynced(request.Email, request.Password);
        //        if (!response.Success)
        //        {
        //            _logger.LogWarning("Unauthorized login attempt for {Email}", request.Email);
        //            return Unauthorized(new { message = response.Message });
        //        }

        //        _logger.LogInformation("User {Email} logged in successfully", request.Email);
        //        return Ok(new { token = response.Item });
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Exception in LoginController for {Email}", request.Email);
        //        return StatusCode(StatusCodes.Status500InternalServerError,
        //            new { message = "An unexpected error occurred. Please try again later." });
        //    }
        //}
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsynced(request.Email, request.Password);
                if (!response.Success)
                {
                    _logger.LogWarning("Unauthorized login attempt for {Email}", request.Email);
                    return Unauthorized(new { message = response.Message });
                }

                _logger.LogInformation("User {Email} logged in successfully", request.Email);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in LoginController for {Email}", request.Email);
                return StatusCode(500,
                    new { message = "An unexpected error occurred. Please try again later." });
            }
        }
    

    }
}