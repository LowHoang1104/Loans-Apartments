using LabService.Models;
using LabService.Models.DTOs;
using LabService.Repositories.Interfaces;
using LabService.Services.Interfaces;

namespace LabService.Services
{
    public class HouseService : IHouseService
    {
        private readonly IHouseRepository _houseRepository;
        private readonly IAuthServiceClient _authServiceClient;
        private readonly ICommentService _commentService;

        public HouseService(IHouseRepository houseRepository, IAuthServiceClient authServiceClient, ICommentService commentService)
        {
            _houseRepository = houseRepository;
            _authServiceClient = authServiceClient;
            _commentService = commentService;
        }

        public async Task<House> CreateHouseAsync(CreateHouseDto dto)
        {
            var house = new House
            {
                LanlordID = dto.LanlordID,
                Address = dto.Address,
                City = dto.City,
                Price = dto.Price,
                Area = dto.Area,
                Description = dto.Description,
                Status = "Available",
                DatePosted = DateTime.UtcNow
            };

            return await _houseRepository.AddHouseAsync(house);
        }

        public async Task<HouseDetailDto> GetHouseDetailsAsync(int houseId)
        {
            var house = await _houseRepository.GetHouseByIdAsync(houseId);
            if (house == null)
            {
                return null;
            }

            // Lấy LanlordName từ Auth Service
            var lanlordName = await _authServiceClient.GetLanlordNameAsync(house.LanlordID) 
                ?? $"Landlord_{house.LanlordID}";

            // Lấy Comments từ CommentService
            var comments = await _commentService.GetCommentsByHouseIdAsync(houseId);
            var commentsList = comments.ToList();

            // Tính AverageRating từ Comments
            var averageRating = commentsList.Any() 
                ? (decimal)commentsList.Average(c => c.Rating) 
                : 0;

            return new HouseDetailDto
            {
                HouseID = house.HouseID,
                Address = house.Address,
                Price = house.Price,
                LanlordName = lanlordName,
                AverageRating = averageRating,
                Comments = commentsList
            };
        }

        public async Task<House> UpdateHouseAsync(int houseId, UpdateHouseDto dto, int lanlordId)
        {
            var house = await _houseRepository.GetHouseByIdAsync(houseId);
            if (house == null)
            {
                throw new ArgumentException($"House with ID {houseId} not found.");
            }

            // Kiểm tra quyền: chỉ Lanlord sở hữu mới được sửa
            if (house.LanlordID != lanlordId)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền sửa nhà này.");
            }

            // Chỉ cập nhật các field được cung cấp
            if (dto.Address != null)
                house.Address = dto.Address;
            if (dto.City != null)
                house.City = dto.City;
            if (dto.Price.HasValue)
                house.Price = dto.Price.Value;
            if (dto.Area.HasValue)
                house.Area = dto.Area;
            if (dto.Description != null)
                house.Description = dto.Description;
            if (dto.Status != null)
                house.Status = dto.Status;

            return await _houseRepository.UpdateHouseAsync(house);
        }

        public async Task<bool> DeleteHouseAsync(int houseId, int lanlordId)
        {
            var house = await _houseRepository.GetHouseByIdAsync(houseId);
            if (house == null)
            {
                return false;
            }

            // Kiểm tra quyền: chỉ Lanlord sở hữu mới được xóa
            if (house.LanlordID != lanlordId)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền xóa nhà này.");
            }

            return await _houseRepository.DeleteHouseAsync(houseId);
        }
    }
}
