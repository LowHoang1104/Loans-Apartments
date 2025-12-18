using LabAuth.Models;
using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;

namespace LabAuth.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly ITokenService _tokenService;
        
        public UserService(IUserRepository userRepository, IRoleRepository roleRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _tokenService = tokenService;
        }
        
        public async Task<AuthResponseDto> LoginStudentAsync(LoginDto dto)
        {
            var role = await _roleRepository.GetByRoleNameAsync("Student")
                ?? throw new Exception("Role Student không tồn tại trong hệ thống.");

            var user = await _userRepository.GetByEmailAndRoleIdAsync(dto.Email, role.RoleID);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Email không tồn tại trong hệ thống.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Mật khẩu không chính xác.");
            }

            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, role.RoleName);
            return new AuthResponseDto 
            { 
                AccessToken = await _tokenService.GenerateAccessTokenAsync(user, role.RoleName), 
                RefreshToken = refreshToken.Token, 
                TypeRole = role.RoleName 
            };
        }

        public async Task<AuthResponseDto> RegisterUserAsync(RegisterDto dto)
        {
            // 1. Kiểm tra Email đã tồn tại
            if (await _userRepository.EmailExistsAsync(dto.Email))
            {
                throw new Exception("Email đã được đăng ký trong hệ thống.");
            }

            // 2. Lấy Role Student
            var role = await _roleRepository.GetByRoleNameAsync("Student");
            if (role == null)
            {
                throw new Exception("Role Student không tồn tại trong hệ thống.");
            }

            // 3. Hash mật khẩu
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // 4. Tạo User và lưu vào DB
            var newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                RoleID = role.RoleID
            };
            
            await _userRepository.AddAsync(newUser);

            // 5. Tạo Access Token và Refresh Token
            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(newUser, role.RoleName);
            refreshToken.NameRole = role.RoleName;
            var accessToken = await _tokenService.GenerateAccessTokenAsync(newUser, role.RoleName);

            return new AuthResponseDto 
            { 
                AccessToken = accessToken, 
                RefreshToken = refreshToken.Token, 
                TypeRole = role.RoleName 
            };
        }
    }
}
