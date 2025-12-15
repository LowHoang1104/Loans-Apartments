using LabService.Data;
using LabService.Models;
using LabService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabService.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly CommentsContext _context;

        public CommentRepository(CommentsContext context)
        {
            _context = context;
        }

        public async Task<Comment> AddCommentAsync(Comment comment)
        {
            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<Comment> GetCommentByIdAsync(int id)
        {
            return await _context.Comments.FindAsync(id);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByHouseIdAsync(int houseId)
        {
            return await _context.Comments
                .Where(c => c.HouseID == houseId)
                .ToListAsync();
        }

        public async Task<Comment> UpdateCommentAsync(Comment comment)
        {
            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<bool> DeleteCommentAsync(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return false;
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
