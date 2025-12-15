using LabService.Models;

namespace LabService.Repositories.Interfaces
{
    public interface IHouseRepository
    {
        Task<House> GetHouseByIdAsync(int id);
        Task<House> AddHouseAsync(House house);
        Task<House> UpdateHouseAsync(House house);
        Task<bool> DeleteHouseAsync(int id);
    }
}
