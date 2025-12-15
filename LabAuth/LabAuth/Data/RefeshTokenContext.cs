using LabAuth.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Data
{
    public class RefeshTokenContext : DbContext
    {
        public DbSet<RefeshToken> RefeshTokens { get; set; }

        public RefeshTokenContext(DbContextOptions<RefeshTokenContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefeshToken>(entity =>
            {
                entity.ToTable("RefeshTokens");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.NameRole)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.RequestNameRoleId)
                    .IsRequired();

                entity.Property(e => e.Token)
                    .IsRequired()
                    .HasMaxLength(4000);

                entity.HasIndex(e => e.Token).IsUnique();

                entity.Property(e => e.ExpiresAt)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .IsRequired();

                entity.Property(e => e.IsRevoked)
                    .HasDefaultValue(false);
            });
        }
    }
}
