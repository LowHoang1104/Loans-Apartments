using LabAuth.Data;
using LabAuth.Models;
using LabAuth.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UsersContext _context;
        
        public UserRepository(UsersContext context)
        {
            _context = context;
        }
        
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailAndRoleIdAsync(string email, int roleId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.RoleID == roleId);
        }

        public async Task<User> AddAsync(User user)
        {
            if (user.UserID == 0) // New user
            {
                user.DateCreated = DateTime.UtcNow;
                _context.Users.Add(user);
            }
            else // Update existing user
            {
                _context.Users.Update(user);
            }
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == id);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
