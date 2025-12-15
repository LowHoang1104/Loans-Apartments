using LabService.Models;
using LabService.Models.DTOs;

namespace LabService.Services.Interfaces
{
    public interface IHouseService
    {
        Task<HouseDetailDto> GetHouseDetailsAsync(int houseId);
        Task<House> CreateHouseAsync(CreateHouseDto dto);
        Task<House> UpdateHouseAsync(int houseId, UpdateHouseDto dto, int lanlordId);
        Task<bool> DeleteHouseAsync(int houseId, int lanlordId);
    }
}
