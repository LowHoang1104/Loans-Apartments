using LabAuth.Models;

namespace LabAuth.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        Task<Role?> GetByRoleNameAsync(string roleName);
        Task<Role?> GetByIdAsync(int id);
        Task<List<Role>> GetAllAsync();
    }
}
