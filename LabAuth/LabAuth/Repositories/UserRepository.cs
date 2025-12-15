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
        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> AddAsync(User user)
        {
                user.DateCreated = DateTime.UtcNow;
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserID == id);
        }
    }
}
