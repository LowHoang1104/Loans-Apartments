using LabAuth.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Data
{
    public class UsersContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public UsersContext(DbContextOptions<UsersContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserID);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                // Cấu hình SocialID là UNIQUE cho các giá trị KHÔNG NULL
                entity.Property(e => e.SocialID);
                entity.Property(e => e.UserType).IsRequired();
            });
        }
    }
}
