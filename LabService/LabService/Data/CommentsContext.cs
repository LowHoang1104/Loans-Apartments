using LabService.Models;
using Microsoft.EntityFrameworkCore;

namespace LabService.Data
{
    /// <summary>
    /// Database Context cho bảng Comments.
    /// Mỗi bảng sử dụng một database riêng biệt.
    /// CommentsContext kết nối đến database: FUHF_CommentsDB
    /// </summary>
    public class CommentsContext : DbContext
    {
        public DbSet<Comment> Comments { get; set; }

        public CommentsContext(DbContextOptions<CommentsContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.CommentID);

                // External FK: UserID (từ Auth Service)
                entity.Property(e => e.UserID).IsRequired();

                // HouseID: Reference đến House trong database khác (FUHF_HousesDB)
                // Không thể tạo Foreign Key constraint vì House nằm ở database riêng biệt
                // Chỉ lưu HouseID như một reference, không có FK constraint
                entity.Property(e => e.HouseID).IsRequired();

                // Bỏ qua navigation property House vì nó nằm ở database khác
                entity.Ignore(e => e.House);

                entity.Property(e => e.Rating).IsRequired().HasColumnType("tinyint");
            });
        }
    }
}
