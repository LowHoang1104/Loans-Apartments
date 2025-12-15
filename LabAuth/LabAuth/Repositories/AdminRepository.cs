using LabAuth.Data;
using LabAuth.Models;
using LabAuth.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AdminsContext _context;
        public AdminRepository(AdminsContext context)
        {
            _context = context;
        }
        public async Task<Admin> GetByEmailAsync(string email)
        {
            return await _context.Admins.FirstOrDefaultAsync(u => u.AdminEmail == email);
        }

        public async Task<Admin?> GetByIdAsync(int id)
        {
            return await _context.Admins.FirstOrDefaultAsync(u => u.AdminID == id);
        }

    }
}
