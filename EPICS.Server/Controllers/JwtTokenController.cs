using EPICS.Server.Application.Dependency.Interface;
using EPICS.Server.Domain.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EPICS.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JwtTokenController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        private readonly ILogger<JwtTokenController> _logger;
        public JwtTokenController(IJwtService jwtService, ILogger<JwtTokenController> logger)
        {
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshRequest request)
        {
            try
            {
                var response = await _jwtService.RefreshToken(request);
                if (!response.Success)
                    return Unauthorized(response); // wrap in Unauthorized()

                return Ok(response); // wrap in Ok()
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in LoginController for Refresh Function");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
