using LabAuth.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAuth.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            // Seed Users
            await SeedUsersAsync(services);
            
            // Seed Lanlords
            await SeedLanlordsAsync(services);
            
            // Seed Admins
            await SeedAdminsAsync(services);
        }

        private static async Task SeedUsersAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<UsersContext>();
            
            // Kiểm tra xem đã có data chưa
            if (await context.Users.AnyAsync())
            {
                return; // Đã có data, không seed lại
            }

            var users = new List<User>
            {
                new User
                {
                    FullName = "Nguyễn Văn An",
                    Email = "student1@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                    UserType = "Student",
                    DateCreated = DateTime.UtcNow.AddDays(-30)
                },
                new User
                {
                    FullName = "Trần Thị Bình",
                    Email = "student2@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                    UserType = "Student",
                    DateCreated = DateTime.UtcNow.AddDays(-25)
                },
                new User
                {
                    FullName = "Lê Văn Cường",
                    Email = "student3@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                    UserType = "Student",
                    DateCreated = DateTime.UtcNow.AddDays(-20)
                },
                new User
                {
                    FullName = "Phạm Thị Dung",
                    Email = "student4@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                    UserType = "Student",
                    DateCreated = DateTime.UtcNow.AddDays(-15)
                },
                new User
                {
                    FullName = "Hoàng Văn Em",
                    Email = "student5@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),
                    UserType = "Student",
                    DateCreated = DateTime.UtcNow.AddDays(-10)
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        private static async Task SeedLanlordsAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<LanlordsContext>();
            
            // Kiểm tra xem đã có data chưa
            if (await context.Lanlords.AnyAsync())
            {
                return; // Đã có data, không seed lại
            }

            var lanlords = new List<Lanlord>
            {
                new Lanlord
                {
                    FullName = "Nguyễn Văn Chủ Nhà",
                    Email = "lanlord1@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),
                    PhoneNumber = "0912345678",
                    VerificationStatus = "Verified",
                    AccountNumber = "1234567890"
                },
                new Lanlord
                {
                    FullName = "Trần Thị Chủ Nhà",
                    Email = "lanlord2@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),
                    PhoneNumber = "0923456789",
                    VerificationStatus = "Verified",
                    AccountNumber = "2345678901"
                },
                new Lanlord
                {
                    FullName = "Lê Văn Chủ Nhà",
                    Email = "lanlord3@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),
                    PhoneNumber = "0934567890",
                    VerificationStatus = "Pending",
                    AccountNumber = "3456789012"
                },
                new Lanlord
                {
                    FullName = "Phạm Thị Chủ Nhà",
                    Email = "lanlord4@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),
                    PhoneNumber = "0945678901",
                    VerificationStatus = "Verified",
                    AccountNumber = "4567890123"
                },
                new Lanlord
                {
                    FullName = "Hoàng Văn Chủ Nhà",
                    Email = "lanlord5@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),
                    PhoneNumber = "0956789012",
                    VerificationStatus = "Pending",
                    AccountNumber = "5678901234"
                }
            };

            await context.Lanlords.AddRangeAsync(lanlords);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAdminsAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AdminsContext>();
            
            // Kiểm tra xem đã có data chưa
            if (await context.Admins.AnyAsync())
            {
                return; // Đã có data, không seed lại
            }

            var admins = new List<Admin>
            {
                new Admin
                {
                    AdminName = "Admin Quản Trị",
                    AdminEmail = "admin@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    LastLogin = DateTime.UtcNow.AddDays(-5)
                },
                new Admin
                {
                    AdminName = "Admin Hệ Thống",
                    AdminEmail = "admin2@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    LastLogin = DateTime.UtcNow.AddDays(-3)
                }
            };

            await context.Admins.AddRangeAsync(admins);
            await context.SaveChangesAsync();
        }
    }
}

