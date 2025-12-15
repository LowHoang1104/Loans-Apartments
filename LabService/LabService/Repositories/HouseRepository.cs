using LabService.Data;
using LabService.Models;
using LabService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabService.Repositories
{
    public class HouseRepository : IHouseRepository
    {
        private readonly HousesContext _context;

        public HouseRepository(HousesContext context)
        {
            _context = context;
        }

        public async Task<House> AddHouseAsync(House house)
        {
            _context.Houses.Add(house);
            await _context.SaveChangesAsync();
            return house;
        }

        public async Task<House> GetHouseByIdAsync(int id)
        {
            return await _context.Houses.FindAsync(id);
        }

        public async Task<House> UpdateHouseAsync(House house)
        {
            _context.Houses.Update(house);
            await _context.SaveChangesAsync();
            return house;
        }

        public async Task<bool> DeleteHouseAsync(int id)
        {
            var house = await _context.Houses.FindAsync(id);
            if (house == null)
            {
                return false;
            }

            _context.Houses.Remove(house);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
