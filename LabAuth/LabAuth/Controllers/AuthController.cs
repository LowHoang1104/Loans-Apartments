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
        private readonly IAdminService _adminService;
        private readonly IStaffService _staffService;
        private readonly ILanlordService _lanlordService;

        public AuthController(IUserService userService, ILanlordService lanlordService, IAdminService adminService, IStaffService staffService)
        {
            _userService = userService;
            _lanlordService = lanlordService;
            _adminService = adminService;
            _staffService = staffService;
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

        // Endpoint Đăng nhập Student
        [HttpPost("login/student")]
        public async Task<IActionResult> LoginStudent([FromBody] LoginDto dto)
        {
            try
            {
                var authResponse = await _userService.LoginStudentAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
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

        // Endpoint Đăng nhập Lanlord
        [HttpPost("login/lanlord")]
        public async Task<IActionResult> LoginLanlord([FromBody] LoginDto dto)
        {
            try
            {
                var authResponse = await _lanlordService.LoginLanlordAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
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

        // Endpoint Đăng nhập Admin
        [HttpPost("login/admin")]
        public async Task<IActionResult> LoginAdmin([FromBody] LoginDto dto)
        {
            try
            {
                var authResponse = await _adminService.LoginAdminAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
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

        // Endpoint Đăng nhập Staff
        [HttpPost("login/staff")]
        public async Task<IActionResult> LoginStaff([FromBody] LoginDto dto)
        {
            try
            {
                var authResponse = await _staffService.LoginStaffAsync(dto);
                return Ok(new { AccessToken = authResponse.AccessToken, RefreshToken = authResponse.RefreshToken, UserType = authResponse.TypeRole });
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
