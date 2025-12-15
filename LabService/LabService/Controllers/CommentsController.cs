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
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        private int? GetUserIdFromClaims()
        {
            var idValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.NameId)?.Value
                ?? User.FindFirst("nameid")?.Value;

            return int.TryParse(idValue, out var id) ? id : (int?)null;
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(Comment), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Comment>> CreateComment([FromBody] CreateCommentDto dto)
        {
            try
            {
                // Lấy UserID từ JWT Claims
                var userId = GetUserIdFromClaims();
                if (!userId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định UserID từ token." });
                }

                // Gán UserID từ JWT vào DTO
                dto.UserID = userId.Value;

                var comment = await _commentService.CreateCommentAsync(dto);
                return CreatedAtAction(nameof(GetCommentById), new { id = comment.CommentID }, comment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the comment.", error = ex.Message });
            }
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Comment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Comment>> GetCommentById(int id)
        {
            try
            {
                var comment = await _commentService.GetCommentByIdAsync(id);
                return Ok(comment);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while getting the comment.", error = ex.Message });
            }
        }

        [HttpGet("house/{houseId}")]
        [ProducesResponseType(typeof(IEnumerable<CommentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsByHouseId(int houseId)
        {
            var comments = await _commentService.GetCommentsByHouseIdAsync(houseId);
            return Ok(comments);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Comment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Comment>> UpdateComment(int id, [FromBody] UpdateCommentDto dto)
        {
            try
            {
                // Lấy UserID từ JWT Claims
                var userId = GetUserIdFromClaims();
                if (!userId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định UserID từ token." });
                }

                var comment = await _commentService.UpdateCommentAsync(id, dto, userId.Value);
                return Ok(comment);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (ArgumentException ex)
            {
                if (ex.Message.Contains("not found"))
                {
                    return NotFound(new { message = ex.Message });
                }
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the comment.", error = ex.Message });
            }
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteComment(int id)
        {
            try
            {
                // Lấy UserID từ JWT Claims
                var userId = GetUserIdFromClaims();
                if (!userId.HasValue)
                {
                    return Unauthorized(new { Error = "Không thể xác định UserID từ token." });
                }

                var result = await _commentService.DeleteCommentAsync(id, userId.Value);
                if (!result)
                {
                    return NotFound(new { message = $"Comment with ID {id} not found." });
                }
                return Ok(new { message = $"Comment with ID {id} has been deleted successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the comment.", error = ex.Message });
            }
        }
    }
}
