using LabAuth.Models;
using LabAuth.Repositories;
using LabAuth.Repositories.Interfaces;
using LabAuth.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LabAuth.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly IRefeshTokenRepository _refreshTokenRepository;
        private readonly IUserRepository _userRepository;

        public TokenService(IConfiguration config,
            IRefeshTokenRepository refreshTokenRepository,
            IUserRepository userRepository)
        {
            _config = config;
            _refreshTokenRepository = refreshTokenRepository;
            _userRepository = userRepository;
        }

        public async Task<string> GenerateAccessTokenAsync(User user, string roleName)
        {
            var jwt = _config.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.NameId, user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.GivenName, user.FullName),
                new Claim(ClaimTypes.Role, roleName) // Thêm Role vào claims
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["AccessTokenMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<RefeshToken> GenerateRefreshTokenAsync(User user, string roleName)
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            string result = Convert.ToBase64String(bytes);
            
            RefeshToken refreshToken = new RefeshToken
            {
                NameRole = roleName,
                RequestNameRoleId = user.UserID,
                Token = result,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_config.GetValue<int>("JwtSettings:RefreshTokenMinutes"))
            };

            await _refreshTokenRepository.RevokedAllTokenAsync(roleName, user.UserID);
            await _refreshTokenRepository.AddAsync(refreshToken);
            return refreshToken;
        }

        public async Task<LabAuth.Models.ReponseDTOs.AuthResponseDto> RefreshAsync(string refreshToken)
        {
            var stored = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (stored == null || stored.IsRevoked || stored.ExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Refresh token không hợp lệ hoặc đã hết hạn.");
            }

            // Lấy user từ database
            var user = await _userRepository.GetByIdAsync(stored.RequestNameRoleId);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Người dùng không tồn tại.");
            }

            var newAccess = await GenerateAccessTokenAsync(user, stored.NameRole);

            return new LabAuth.Models.ReponseDTOs.AuthResponseDto
            {
                AccessToken = newAccess,
                RefreshToken = refreshToken, // Giữ nguyên refresh token cũ
                TypeRole = stored.NameRole
            };
        }
    }
}
