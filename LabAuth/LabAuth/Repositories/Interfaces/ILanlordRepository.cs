using LabAuth.Models;

namespace LabAuth.Repositories.Interfaces
{
    public interface ILanlordRepository
    {
        Task<Lanlord> GetByEmailAsync(string email);
        Task<Lanlord> AddAsync(Lanlord lanlord);
        Task<Lanlord?> GetByIdAsync(int id);
    }
}
