using LabAuth.Data;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;



namespace LabAuth.Controllers

{

    [ApiController]

    [Route("admin")]

    [Authorize(Roles = "Admin,Staff")]

    public class AdminController : ControllerBase

    {

        private readonly UsersContext _usersContext;

        private readonly RolesContext _rolesContext;



        public AdminController(UsersContext usersContext, RolesContext rolesContext)

        {

            _usersContext = usersContext;

            _rolesContext = rolesContext;

        }



        [HttpGet("landlords/pending")]

        public async Task<IActionResult> GetPendingLanlords()

        {

            var lanlordRole = await _rolesContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Lanlord");

            if (lanlordRole == null)

            {

                return NotFound("Role Lanlord không tồn tại.");

            }



            var pending = await _usersContext.Users

                .Where(u => u.RoleID == lanlordRole.RoleID && u.VerificationStatus != "Verified")

                .Select(u => new

                {

                    u.UserID,

                    u.FullName,

                    u.Email,

                    u.PhoneNumber,

                    u.VerificationStatus

                })

                .ToListAsync();



            return Ok(pending);

        }



        [HttpPut("landlords/{id}/verify")]

        public async Task<IActionResult> VerifyLanlord(int id, [FromQuery] string status = "Verified")

        {

            var lanlordRole = await _rolesContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Lanlord");

            if (lanlordRole == null)

            {

                return NotFound("Role Lanlord không tồn tại.");

            }



            var user = await _usersContext.Users

                .FirstOrDefaultAsync(u => u.UserID == id && u.RoleID == lanlordRole.RoleID);

            if (user == null)

            {

                return NotFound();

            }



            user.VerificationStatus = status;

            await _usersContext.SaveChangesAsync();



            return Ok(new { Message = $"Cập nhật trạng thái landlord {id} thành '{status}' thành công." });

        }

    }

}

