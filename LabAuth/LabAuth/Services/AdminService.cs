using LabAuth.Models;
using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;

namespace LabAuth.Services
{
    public class AdminService: IAdminService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly ITokenService _tokenService;
        public AdminService(IAdminRepository adminRepository, ITokenService tokenService)
        {
            _adminRepository = adminRepository;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto> LoginAdminAsync(LoginDto dto)
        {
            if (dto.TypeRole == "Admin")
            {
                var user = await _adminRepository.GetByEmailAsync(dto.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Sai Email hoặc mật khẩu.");
                }
                RefeshToken refeshToken = await _tokenService.GenerateRefreshAdminToken(user);
                return new AuthResponseDto { AccessToken = await _tokenService.GenerateAccessAdminToken(user), RefreshToken = refeshToken.Token, TypeRole = refeshToken.NameRole };
            }
            else
            {
                throw new UnauthorizedAccessException("Sai Vai trò đăng nhập.");
            }
        }
    }
}
