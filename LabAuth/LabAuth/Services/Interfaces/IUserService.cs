using LabAuth.Models;
using LabAuth.Models.DTOs;
using LabAuth.Models.ReponseDTOs;

namespace LabAuth.Services.Interfaces
{
    public interface IUserService
    {
        Task<AuthResponseDto> RegisterUserAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginStudentAsync(LoginDto dto);
    }
}
