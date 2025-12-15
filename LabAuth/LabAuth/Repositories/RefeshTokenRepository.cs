using LabAuth.Data;
using LabAuth.Models;
using LabAuth.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Repositories
{
    public class RefeshTokenRepository : IRefeshTokenRepository
    {
        private readonly RefeshTokenContext context;
        public RefeshTokenRepository(RefeshTokenContext refeshToken)
        {
            context = refeshToken;
        }
        public async Task<RefeshToken> AddAsync(RefeshToken refeshToken)
        {
            
            context.Add(refeshToken);
            await context.SaveChangesAsync();
            return refeshToken;
        }

        public async Task RevokedAllTokenAsync(String typeName,int id)
        {
                await context.RefeshTokens
                            .Where(u => u.NameRole == typeName)
                            .Where(u => u.RequestNameRoleId == id)
                            .ExecuteUpdateAsync(s =>
                            s.SetProperty(u => u.IsRevoked, true));       
        }

        public async Task<RefeshToken?> GetByTokenAsync(string token)
        {
            return await context.RefeshTokens.FirstOrDefaultAsync(a => a.Token == token);
        }
    }
}
