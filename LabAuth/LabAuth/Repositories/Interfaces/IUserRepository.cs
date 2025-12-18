using LabAuth.Models;

namespace LabAuth.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAndRoleIdAsync(string email, int roleId);
        Task<bool> EmailExistsAsync(string email);
    }
}
