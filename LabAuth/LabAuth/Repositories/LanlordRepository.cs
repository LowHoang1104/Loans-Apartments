using LabAuth.Data;
using LabAuth.Models;
using LabAuth.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Repositories
{
    public class LanlordRepository : ILanlordRepository
    {
        private readonly LanlordsContext _context;
        public LanlordRepository(LanlordsContext context)
        {
            _context = context;
        }
        public async Task<Lanlord> AddAsync(Lanlord lanlord)
        {
            lanlord.VerificationStatus = "Unverified";
            _context.Lanlords.Add(lanlord);
            await _context.SaveChangesAsync();
            return lanlord;
        }

        public async Task<Lanlord> GetByEmailAsync(string email)
        {
            return await _context.Lanlords.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Lanlord?> GetByIdAsync(int id)
        {
            return await _context.Lanlords.FirstOrDefaultAsync(u => u.LanlordID == id);
        }
    }
}
