using LabAuth.Models;
using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;

namespace LabAuth.Services
{
    public class LanlordService : ILanlordService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ITokenService _tokenService;
        
        public LanlordService(IUserRepository userRepository, IRoleRepository roleRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _tokenService = tokenService;
        }
        
        public async Task<AuthResponseDto> RegisterLanlordAsync(RegisterDto dto)
        {
            // 1. Kiểm tra số điện thoại bắt buộc
            if (string.IsNullOrEmpty(dto.PhoneNumber))
            {
                throw new Exception("Số điện thoại là bắt buộc cho chủ nhà.");
            }

            // 2. Kiểm tra Email đã tồn tại
            if (await _userRepository.EmailExistsAsync(dto.Email))
            {
                throw new Exception("Email đã được đăng ký trong hệ thống.");
            }

            // 3. Lấy Role Lanlord
            var role = await _roleRepository.GetByRoleNameAsync("Lanlord");
            if (role == null)
            {
                throw new Exception("Role Lanlord không tồn tại trong hệ thống.");
            }

            // 4. Hash mật khẩu
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // 5. Tạo User (Lanlord) và lưu vào DB
            var newLanlord = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                PhoneNumber = dto.PhoneNumber,
                RoleID = role.RoleID,
                VerificationStatus = "Pending" // Mặc định là Pending
            };
            
            await _userRepository.AddAsync(newLanlord);

            // 6. Tạo Access Token và Refresh Token
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(newLanlord, role.RoleName);
            var accessToken = await _tokenService.GenerateAccessTokenAsync(newLanlord, role.RoleName);

            return new AuthResponseDto 
            { 
                AccessToken = accessToken, 
                RefreshToken = refreshToken.Token, 
                TypeRole = role.RoleName 
            };
        }

        public async Task<AuthResponseDto> LoginLanlordAsync(LoginDto dto)
        {
            var role = await _roleRepository.GetByRoleNameAsync("Lanlord")
                ?? throw new Exception("Role Lanlord không tồn tại trong hệ thống.");

            var user = await _userRepository.GetByEmailAndRoleIdAsync(dto.Email, role.RoleID);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Email không tồn tại trong hệ thống.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Mật khẩu không chính xác.");
            }

            if (user.VerificationStatus != "Verified")
            {
                throw new UnauthorizedAccessException("Tài khoản chủ nhà chưa được xác minh.");
            }

            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, role.RoleName);
            return new AuthResponseDto 
            { 
                AccessToken = await _tokenService.GenerateAccessTokenAsync(user, role.RoleName), 
                RefreshToken = refreshToken.Token, 
                TypeRole = role.RoleName 
            };
        }
    }
}
