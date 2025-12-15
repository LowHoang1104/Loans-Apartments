using LabService.Models;
using Microsoft.EntityFrameworkCore;

namespace LabService.Data
{
    /// <summary>
    /// Database Context cho bảng Houses.
    /// Mỗi bảng sử dụng một database riêng biệt.
    /// HousesContext kết nối đến database: FUHF_HousesDB
    /// </summary>
    public class HousesContext : DbContext
    {
        public DbSet<House> Houses { get; set; }

        public HousesContext(DbContextOptions<HousesContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<House>(entity =>
            {
                entity.HasKey(e => e.HouseID);

                // External FK: LanlordID (từ Auth Service), không cần định nghĩa mối quan hệ EF
                entity.Property(e => e.LanlordID).IsRequired();

                entity.Property(e => e.Address).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Price).HasColumnType("decimal(10, 2)").IsRequired();
                entity.Property(e => e.Status).IsRequired().HasDefaultValue("Available");

                // Bỏ qua navigation property Comments vì nó nằm ở database khác (FUHF_CommentsDB)
                entity.Ignore(e => e.Comments);
            });
        }
    }
}
