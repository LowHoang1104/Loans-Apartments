using LabAuth.Data;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;



namespace LabAuth.Controllers

{

    [ApiController]

    [Route("api")]

    public class UserInfoController : ControllerBase

    {

        private readonly UsersContext _usersContext;

        private readonly RolesContext _rolesContext;



        public UserInfoController(UsersContext usersContext, RolesContext rolesContext)

        {

            _usersContext = usersContext;

            _rolesContext = rolesContext;

        }



        [HttpGet("users/{id}/name")]

        public async Task<ActionResult<string>> GetUserName(int id)

        {

            var user = await _usersContext.Users.FirstOrDefaultAsync(u => u.UserID == id);

            if (user == null)

            {

                return NotFound();

            }

            return Ok(user.FullName);

        }



        [HttpGet("lanlords/{id}/name")]

        public async Task<ActionResult<string>> GetLanlordName(int id)

        {

            // Tìm role Lanlord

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



            return Ok(user.FullName);

        }

    }

}

