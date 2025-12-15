using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LabAuth.Data.Migrations.UsersMigrations
{
    /// <inheritdoc />
    public partial class InitialCreate_Update1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_SocialID",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_SocialID",
                table: "Users",
                column: "SocialID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_SocialID",
                table: "Users");

            migrationBuilder.CreateIndex(
                name: "IX_Users_SocialID",
                table: "Users",
                column: "SocialID",
                unique: true,
                filter: "[SocialID] IS NOT NULL");
        }
    }
}
