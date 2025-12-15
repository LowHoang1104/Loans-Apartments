using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;

namespace LabAuth.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AuthResponseDto> LoginAdminAsync(LoginDto dto);
    }
}
