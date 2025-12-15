using LabAuth.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Data
{
    public class AdminsContext : DbContext
    {
        public DbSet<Admin> Admins { get; set; }

        public AdminsContext(DbContextOptions<AdminsContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(e => e.AdminID);
                entity.Property(e => e.AdminEmail).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.AdminEmail).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired();
            });
        }
    }
}
