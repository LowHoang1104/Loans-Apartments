using LabAuth.Models;
using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;

namespace LabAuth.Services
{
    public class LanlordService : ILanlordService
    {
        private readonly ILanlordRepository _lanlordRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        public LanlordService(ILanlordRepository lanlordRepository, IUserRepository userRepository, ITokenService tokenService) { 
            _lanlordRepository = lanlordRepository;
            _userRepository = userRepository;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto> RegisterLanlordAsync(RegisterDto dto)
        {
            // 1. Kiểm tra số điện thoại bắt buộc
            if (string.IsNullOrEmpty(dto.PhoneNumber))
            {
                throw new Exception("Số điện thoại là bắt buộc cho chủ nhà.");
            }

            // 2. Kiểm tra Email tồn tại trong DB_Users và DB_Lanlords
            if (await _lanlordRepository.GetByEmailAsync(dto.Email) != null)
            {
                throw new Exception("Email đã được đăng ký trong hệ thống Lanlord.");
            }

            if (await _userRepository.GetByEmailAsync(dto.Email) != null)
            {
                throw new Exception("Email đã được đăng ký trong hệ thống User.");
            }

            // 3. Hash mật khẩu
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // 4. Tạo Lanlord và lưu vào DB_Lanlords
            var newLanlord = new Lanlord
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = passwordHash,
                VerificationStatus = "Pending" // Mặc định là Pending
            };
            await _lanlordRepository.AddAsync(newLanlord);

            // 5. Tạo Access Token và Refresh Token cho Lanlord mới
            var refreshToken = await _tokenService.GenerateRefreshLanlordToken(newLanlord);
            var accessToken = await _tokenService.GenerateAccessLanlordToken(newLanlord);

            return new AuthResponseDto 
            { 
                AccessToken = accessToken, 
                RefreshToken = refreshToken.Token, 
                TypeRole = "Lanlord" 
            };
        }

        public async Task<AuthResponseDto> LoginLanlordAsync(LoginDto dto)
        {
            if (dto.TypeRole == "Lanlord")
            {
                var user = await _lanlordRepository.GetByEmailAsync(dto.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Sai Email hoặc mật khẩu.");
                }
                RefeshToken refeshToken = await _tokenService.GenerateRefreshLanlordToken(user);
                return new AuthResponseDto { AccessToken = await _tokenService.GenerateAccessLanlordToken(user), RefreshToken = refeshToken.Token, TypeRole = refeshToken.NameRole };
            }
            else
            {
                throw new UnauthorizedAccessException("Sai Vai trò đăng nhập.");
            }
        }
    }
}
