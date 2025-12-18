using LabAuth.Models;

using Microsoft.EntityFrameworkCore;



namespace LabAuth.Data

{

    /// <summary>

    /// DbContext cho database người dùng (Users).

    /// </summary>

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

                entity.Property(e => e.SocialID);

                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);

                entity.Property(e => e.PasswordHash).IsRequired();



                entity.Property(e => e.RoleID).IsRequired();

                entity.Property(e => e.PhoneNumber).HasMaxLength(20);

                entity.Property(e => e.AccountNumber).HasMaxLength(50);

                entity.Property(e => e.VerificationStatus).HasMaxLength(50);

                entity.Property(e => e.DateCreated).IsRequired();

            });

        }

    }

}

