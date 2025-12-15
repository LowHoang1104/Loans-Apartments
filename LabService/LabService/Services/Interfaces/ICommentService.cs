using LabService.Models;
using LabService.Models.DTOs;

namespace LabService.Services.Interfaces
{
    public interface ICommentService
    {
        Task<Comment> CreateCommentAsync(CreateCommentDto dto);
        Task<Comment> GetCommentByIdAsync(int id);
        Task<IEnumerable<CommentDto>> GetCommentsByHouseIdAsync(int houseId);
        Task<Comment> UpdateCommentAsync(int commentId, UpdateCommentDto dto, int userId);
        Task<bool> DeleteCommentAsync(int commentId, int userId);
    }
}
