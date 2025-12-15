using LabAuth.Models.DTOs;
using LabAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LabAuth.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RefeshTokenController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public RefeshTokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        // Endpoint: POST /RefeshToken/refresh
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { Error = "RefreshToken is required." });
            }

            try
            {
                var authResponse = await _tokenService.RefreshAsync(request.RefreshToken);
                return Ok(new
                {
                    AccessToken = authResponse.AccessToken,
                    RefreshToken = authResponse.RefreshToken,
                    UserType = authResponse.TypeRole
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { Error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
