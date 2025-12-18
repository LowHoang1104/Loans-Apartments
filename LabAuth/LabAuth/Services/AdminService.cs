using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;

namespace LabAuth.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        
        public AdminService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }
        
        public async Task<AuthResponseDto> LoginAdminAsync(LoginDto dto)
        {
            var roleName = "Admin";

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Email không tồn tại trong hệ thống.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Mật khẩu không chính xác.");
            }

            // Cập nhật LastLogin
            user.LastLogin = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, roleName);
            return new AuthResponseDto 
            { 
                AccessToken = await _tokenService.GenerateAccessTokenAsync(user, roleName), 
                RefreshToken = refreshToken.Token, 
                TypeRole = roleName 
            };
        }
    }
}
