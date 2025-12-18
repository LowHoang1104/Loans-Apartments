using LabService.Models;
using LabService.Models.DTOs;
using LabService.Repositories.Interfaces;
using LabService.Services.Interfaces;
using System.Linq;

namespace LabService.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IHouseRepository _houseRepository;
        private readonly IAuthServiceClient _authServiceClient;

        public CommentService(ICommentRepository commentRepository, IHouseRepository houseRepository, IAuthServiceClient authServiceClient)
        {
            _commentRepository = commentRepository;
            _houseRepository = houseRepository;
            _authServiceClient = authServiceClient;
        }

        public async Task<Comment> CreateCommentAsync(CreateCommentDto dto)
        {
            var house = await _houseRepository.GetHouseByIdAsync(dto.HouseID);
            if (house == null)
            {
                throw new ArgumentException($"Không tìm thấy nhà với mã {dto.HouseID}.");
            }

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                throw new ArgumentException("Điểm đánh giá phải nằm trong khoảng từ 1 đến 5.");
            }

            var comment = new Comment
            {
                UserID = dto.UserID,
                HouseID = dto.HouseID,
                Rating = dto.Rating,
                Content = dto.Content,
                DatePosted = DateTime.UtcNow
            };

            return await _commentRepository.AddCommentAsync(comment);
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByHouseIdAsync(int houseId)
        {
            var comments = await _commentRepository.GetCommentsByHouseIdAsync(houseId);
            
            var commentDtos = new List<CommentDto>();
            foreach (var comment in comments)
            {
                // Lấy UserName từ Auth Service
                var userName = await _authServiceClient.GetUserNameAsync(comment.UserID) 
                    ?? $"User_{comment.UserID}";

                commentDtos.Add(new CommentDto
                {
                    CommentID = comment.CommentID,
                    UserName = userName,
                    Rating = comment.Rating,
                    Content = comment.Content
                });
            }

            return commentDtos;
        }

        public async Task<Comment> GetCommentByIdAsync(int id)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(id);
            if (comment == null)
            {
                throw new ArgumentException($"Không tìm thấy bình luận với mã {id}.");
            }
            return comment;
        }

        public async Task<Comment> UpdateCommentAsync(int commentId, UpdateCommentDto dto, int userId)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            if (comment == null)
            {
                throw new ArgumentException($"Comment with ID {commentId} not found.");
            }

            if (comment.UserID != userId)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền sửa bình luận này.");
            }

            if (dto.Rating.HasValue)
            {
                if (dto.Rating.Value < 1 || dto.Rating.Value > 5)
                {
                    throw new ArgumentException("Điểm đánh giá phải nằm trong khoảng từ 1 đến 5.");
                }
                comment.Rating = dto.Rating.Value;
            }

            if (dto.Content != null)
                comment.Content = dto.Content;

            return await _commentRepository.UpdateCommentAsync(comment);
        }

        public async Task<bool> DeleteCommentAsync(int commentId, int userId)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            if (comment == null)
            {
                return false;
            }

            if (comment.UserID != userId)
            {
                throw new UnauthorizedAccessException("Bạn không có quyền xóa bình luận này.");
            }

            return await _commentRepository.DeleteCommentAsync(commentId);
        }
    }
}
