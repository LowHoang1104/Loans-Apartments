using LabAuth.Models.DTOs;

using LabAuth.Models.ReponseDTOs;

using LabAuth.Repositories.Interfaces;

using LabAuth.Services.Interfaces;



namespace LabAuth.Services

{

    public class StaffService : IStaffService

    {

        private readonly IUserRepository _userRepository;

        private readonly IRoleRepository _roleRepository;

        private readonly ITokenService _tokenService;



        public StaffService(IUserRepository userRepository, IRoleRepository roleRepository, ITokenService tokenService)

        {

            _userRepository = userRepository;

            _roleRepository = roleRepository;

            _tokenService = tokenService;

        }



        public async Task<AuthResponseDto> LoginStaffAsync(LoginDto dto)

        {

            var role = await _roleRepository.GetByRoleNameAsync("Staff")
                ?? throw new Exception("Role Staff không tồn tại trong hệ thống.");


            var user = await _userRepository.GetByEmailAndRoleIdAsync(dto.Email, role.RoleID);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Email không tồn tại trong hệ thống.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Mật khẩu không chính xác.");
            }


            var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, role.RoleName);



            return new AuthResponseDto

            {

                AccessToken = await _tokenService.GenerateAccessTokenAsync(user, role.RoleName),

                RefreshToken = refreshToken.Token,

                TypeRole = role.RoleName

            };

        }

    }

}

