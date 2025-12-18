using LabAuth.Models;
namespace LabAuth.Services.Interfaces
{
    public interface ITokenService
    {
        // ===== ACCESS TOKEN =====
        Task<string> GenerateAccessTokenAsync(User user, string roleName);

        // ===== REFRESH TOKEN =====
        Task<RefeshToken> GenerateRefreshTokenAsync(User user, string roleName);

        // ===== REFRESH FLOW =====
        Task<LabAuth.Models.ReponseDTOs.AuthResponseDto> RefreshAsync(string refreshToken);
    }
}
