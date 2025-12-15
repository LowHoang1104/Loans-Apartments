using LabAuth.Models.DTOs;
using LabAuth.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LabAuth.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAdminService _ad;
        private readonly ILanlordService _lanlordService;
        private readonly ITokenService _tokenService;
        public AuthController(IUserService userService, ILanlordService lanlordService, ITokenService tokenService, IAdminService ad)
        {
            _userService = userService;
            _lanlordService = lanlordService;
            _tokenService = tokenService;
            _ad = ad;
        }

        // Endpoint Đăng ký User (Student)
        [HttpPost("register/user")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterDto dto)
        {
            try
            {
                var authResponse = await _userService.RegisterUserAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // Endpoint Đăng ký Lanlord (Chủ nhà)
        [HttpPost("register/lanlord")]
        public async Task<IActionResult> RegisterLanlord([FromBody] RegisterDto dto)
        {
            try
            {
                var authResponse = await _lanlordService.RegisterLanlordAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // Endpoint Đăng nhập chung
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // Logic sẽ gọi cả UserService và LanlordService để tìm kiếm và trả về token/vai trò
            // ... (Logic tìm kiếm trong cả 2 bảng)
            try
            {
                // Thử đăng nhập User
                if (string.IsNullOrEmpty(dto.TypeRole))
                {
                    return BadRequest(new { Error = "Cần cung cấp vai trò đăng nhập." });
                }
                else if(dto.TypeRole == "Student")
                {
                    var authResponse = await _userService.LoginStudentAsync(dto);
                    return Ok(new { AccessToken = authResponse.AccessToken, RefeshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
                }
                else if(dto.TypeRole == "Lanlord")
                {
                    var authResponse = await _lanlordService.LoginLanlordAsync(dto);
                    return Ok(new { AccessToken = authResponse.AccessToken, RefeshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
                }
                else if(dto.TypeRole == "Admin")
                {
                    var authResponse = await _ad.LoginAdminAsync(dto);
                    return Ok(new { AccessToken = authResponse.AccessToken, RefeshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
                }
                else
                {
                    return BadRequest(new { Error = "Vai trò đăng nhập không hợp lệ." });
                }

            }
            catch (UnauthorizedAccessException)
            {
                // Thử đăng nhập Lanlord (Nếu User thất bại)
                // var token = await _lanlordService.LoginAsync(dto); 
                // return Ok(new { Token = token, UserType = "Lanlord" });
                return Unauthorized(new { Error = "Sai Email hoặc mật khẩu." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
