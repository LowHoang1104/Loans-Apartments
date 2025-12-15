using LabAuth.Models;

namespace LabAuth.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin> GetByEmailAsync(string email);
        Task<Admin?> GetByIdAsync(int id);
    }
}
