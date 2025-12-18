using LabAuth.Models;

using Microsoft.EntityFrameworkCore;



namespace LabAuth.Data

{

    /// <summary>

    /// DbContext cho database quyền (Roles).

    /// </summary>

    public class RolesContext : DbContext

    {

        public DbSet<Role> Roles { get; set; }



        public RolesContext(DbContextOptions<RolesContext> options) : base(options) { }



        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            modelBuilder.Entity<Role>(entity =>

            {

                entity.HasKey(e => e.RoleID);

                entity.Property(e => e.RoleID).ValueGeneratedOnAdd();

                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);

                entity.HasIndex(e => e.RoleName).IsUnique();

                entity.Property(e => e.Description).HasMaxLength(255);

            });

        }

    }

}

