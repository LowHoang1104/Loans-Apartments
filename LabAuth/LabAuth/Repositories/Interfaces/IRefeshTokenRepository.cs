using LabAuth.Models;

namespace LabAuth.Repositories.Interfaces
{
    public interface IRefeshTokenRepository
    {
        Task<RefeshToken> AddAsync(RefeshToken refeshToken);
        Task RevokedAllTokenAsync(String typeName, int id);
        Task<RefeshToken?> GetByTokenAsync(string token);
    }
}
