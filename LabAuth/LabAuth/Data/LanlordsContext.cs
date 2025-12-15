using LabAuth.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Data
{
    public class LanlordsContext : DbContext
    {
        public DbSet<Lanlord> Lanlords { get; set; }

        public LanlordsContext(DbContextOptions<LanlordsContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Lanlord>(entity =>
            {
                entity.HasKey(e => e.LanlordID);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.VerificationStatus).IsRequired().HasDefaultValue("Pending");
            });
        }
    }
}
