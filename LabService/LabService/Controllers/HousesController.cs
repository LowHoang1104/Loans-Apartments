using LabService.Models;
using LabService.Models.DTOs;
using LabService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace LabService.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class HousesController : ControllerBase
    {
        private readonly IHouseService _houseService;

        public HousesController(IHouseService houseService)
        {
            _houseService = houseService;
        }

        private int? GetLanlordIdFromClaims()
        {
            var idValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                ?? User.FindFirst("nameid")?.Value;

            return int.TryParse(idValue, out var id) ? id : (int?)null;
        }

        [HttpPost]
        [Authorize(Roles = "Lanlord")]
        public async Task<ActionResult<House>> CreateHouse([FromBody] CreateHouseDto dto)
        {
            try
            {
                // Lấy LanlordID từ JWT Claims (NameId claim)
                var lanlordId = GetLanlordIdFromClaims();
                if (!lanlordId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định LanlordID từ token." });
                }

                // Gán LanlordID từ JWT vào DTO
                dto.LanlordID = lanlordId.Value;

                var house = await _houseService.CreateHouseAsync(dto);
                return CreatedAtAction(nameof(GetHouseById), new { id = house.HouseID }, house);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi tạo nhà.", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(HouseDetailDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<HouseDetailDto>> GetHouseById(int id)
        {
            var house = await _houseService.GetHouseDetailsAsync(id);
            if (house == null)
            {
                return NotFound(new { message = $"House with ID {id} not found." });
            }
            return Ok(house);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Lanlord")]
        [ProducesResponseType(typeof(House), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<House>> UpdateHouse(int id, [FromBody] UpdateHouseDto dto)
        {
            try
            {
                // Lấy LanlordID từ JWT Claims
                var lanlordId = GetLanlordIdFromClaims();
                if (!lanlordId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định LanlordID từ token." });
                }

                var house = await _houseService.UpdateHouseAsync(id, dto, lanlordId.Value);
                return Ok(house);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi cập nhật thông tin nhà.", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Lanlord")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteHouse(int id)
        {
            try
            {
                // Lấy LanlordID từ JWT Claims
                var lanlordId = GetLanlordIdFromClaims();
                if (!lanlordId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định LanlordID từ token." });
                }

                var result = await _houseService.DeleteHouseAsync(id, lanlordId.Value);
                if (!result)
                {
                    return NotFound(new { message = $"House with ID {id} not found." });
                }
                return Ok(new { message = $"House with ID {id} has been deleted successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi khi xóa nhà.", error = ex.Message });
            }
        }
    }
}
