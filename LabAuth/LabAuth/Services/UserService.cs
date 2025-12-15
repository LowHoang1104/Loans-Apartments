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
        private readonly ILanlordRepository _lanlordRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly ITokenService _tokenService;
        public UserService(IUserRepository userRepository, ILanlordRepository lanlordRepository, IAdminRepository adminRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _lanlordRepository = lanlordRepository;
            _adminRepository = adminRepository;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto> LoginStudentAsync(LoginDto dto)
        {
            if(dto.TypeRole == "Student")
            {
                var user = await _userRepository.GetByEmailAsync(dto.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                {
                    throw new UnauthorizedAccessException("Sai Email hoặc mật khẩu.");
                }
                RefeshToken refeshToken = await _tokenService.GenerateRefreshStudentToken(user);
                return new AuthResponseDto { AccessToken = await _tokenService.GenerateAccessStudentToken(user), RefreshToken = refeshToken.Token, TypeRole = refeshToken.NameRole };
            }
            else
            {
                throw new UnauthorizedAccessException("Sai Vai trò đăng nhập.");
            }              
        }

       
        public async Task<AuthResponseDto> RegisterUserAsync(RegisterDto dto)
        {
            // 1. Kiểm tra Email tồn tại trong DB_Users và DB_Lanlords
            if (await _userRepository.GetByEmailAsync(dto.Email) != null)
            {
                throw new Exception("Email đã được đăng ký trong hệ thống User.");
            }

            if (await _lanlordRepository.GetByEmailAsync(dto.Email) != null)
            {
                throw new Exception("Email đã được đăng ký trong hệ thống Lanlord.");
            }

            // 2. Hash mật khẩu
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // 3. Tạo User và lưu vào DB_Users
            var newUser = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                UserType = "Student" // Mặc định là Student
            };
            await _userRepository.AddAsync(newUser);

            // 4. Tạo Access Token và Refresh Token cho User mới
            var refreshToken = await _tokenService.GenerateRefreshStudentToken(newUser);
            var accessToken = await _tokenService.GenerateAccessStudentToken(newUser);

            return new AuthResponseDto 
            { 
                AccessToken = accessToken, 
                RefreshToken = refreshToken.Token, 
                TypeRole = "Student" 
            };
        }
    }
}
