using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;

namespace LabAuth.Services.Interfaces
{
    public interface ILanlordService
    {
        Task<AuthResponseDto> RegisterLanlordAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginLanlordAsync(LoginDto dto);
    }
}
