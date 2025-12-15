using LabAuth.Models;
namespace LabAuth.Services.Interfaces
{
    // Interface
    public interface ITokenService
    {
        // ===== ACCESS TOKEN =====
        Task<string> GenerateAccessStudentToken(User user);
        Task<string> GenerateAccessLanlordToken(Lanlord lanlord);
        Task<string> GenerateAccessAdminToken(Admin admin);

        // ===== REFRESH TOKEN =====
        Task<RefeshToken> GenerateRefreshStudentToken(User user);
        Task<RefeshToken> GenerateRefreshLanlordToken(Lanlord lanlord);
        Task<RefeshToken> GenerateRefreshAdminToken(Admin admin);

        // ===== REFRESH FLOW =====
        Task<LabAuth.Models.ReponseDTOs.AuthResponseDto> RefreshAsync(string refreshToken);
    }
}
