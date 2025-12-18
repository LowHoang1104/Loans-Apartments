using LabAuth.Models.DTOs;

using LabAuth.Models.ReponseDTOs;



namespace LabAuth.Services.Interfaces

{

    public interface IStaffService

    {

        Task<AuthResponseDto> LoginStaffAsync(LoginDto dto);

    }

}

