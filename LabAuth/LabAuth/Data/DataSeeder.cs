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



            // Seed Roles trước

            await SeedRolesAsync(services);

            

            // Seed Users (Student, Lanlord, Admin)

            await SeedUsersAsync(services);

        }



        private static async Task SeedRolesAsync(IServiceProvider services)

        {

            var roleContext = services.GetRequiredService<RolesContext>();

            

            // Kiểm tra xem đã có data chưa

            if (await roleContext.Roles.AnyAsync())

            {

                return; // Đã có data, không seed lại

            }



            var roles = new List<Role>
            {
                new Role { RoleName = "Student", Description = "Sinh viên - người thuê phòng" },
                new Role { RoleName = "Lanlord", Description = "Chủ nhà - người cho thuê phòng" },
                new Role { RoleName = "Admin", Description = "Quản trị viên hệ thống" },
                new Role { RoleName = "Staff", Description = "Nhân viên hỗ trợ" }
            };



            await roleContext.Roles.AddRangeAsync(roles);

            await roleContext.SaveChangesAsync();

        }



        private static async Task SeedUsersAsync(IServiceProvider services)

        {

            var userContext = services.GetRequiredService<UsersContext>();

            var roleContext = services.GetRequiredService<RolesContext>();

            

            // Kiểm tra xem đã có data chưa

            if (await userContext.Users.AnyAsync())

            {

                return; // Đã có data, không seed lại

            }



            // Lấy các Role

            var studentRole = await roleContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Student");
            var lanlordRole = await roleContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Lanlord");
            var adminRole = await roleContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
            var staffRole = await roleContext.Roles.FirstOrDefaultAsync(r => r.RoleName == "Staff");



            if (studentRole == null || lanlordRole == null || adminRole == null || staffRole == null)

            {

                throw new Exception("Roles chưa được seed. Vui lòng seed Roles trước.");

            }



            var users = new List<User>

            {

                // Students

                new User

                {

                    FullName = "Nguyễn Văn An",

                    Email = "student1@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),

                    RoleID = studentRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-30)

                },

                new User

                {

                    FullName = "Trần Thị Bình",

                    Email = "student2@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),

                    RoleID = studentRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-25)

                },

                new User

                {

                    FullName = "Lê Văn Cường",

                    Email = "student3@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),

                    RoleID = studentRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-20)

                },

                new User

                {

                    FullName = "Phạm Thị Dung",

                    Email = "student4@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),

                    RoleID = studentRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-15)

                },

                new User

                {

                    FullName = "Hoàng Văn Em",

                    Email = "student5@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student123!"),

                    RoleID = studentRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-10)

                },

                

                // Lanlords

                new User

                {

                    FullName = "Nguyễn Văn Chủ Nhà",

                    Email = "lanlord1@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),

                    PhoneNumber = "0912345678",

                    AccountNumber = "1234567890",

                    VerificationStatus = "Verified",

                    RoleID = lanlordRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-30)

                },

                new User

                {

                    FullName = "Trần Thị Chủ Nhà",

                    Email = "lanlord2@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),

                    PhoneNumber = "0923456789",

                    AccountNumber = "2345678901",

                    VerificationStatus = "Verified",

                    RoleID = lanlordRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-28)

                },

                new User

                {

                    FullName = "Lê Văn Chủ Nhà",

                    Email = "lanlord3@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),

                    PhoneNumber = "0934567890",

                    AccountNumber = "3456789012",

                    VerificationStatus = "Pending",

                    RoleID = lanlordRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-25)

                },

                new User

                {

                    FullName = "Phạm Thị Chủ Nhà",

                    Email = "lanlord4@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),

                    PhoneNumber = "0945678901",

                    AccountNumber = "4567890123",

                    VerificationStatus = "Verified",

                    RoleID = lanlordRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-22)

                },

                new User

                {

                    FullName = "Hoàng Văn Chủ Nhà",

                    Email = "lanlord5@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lanlord123!"),

                    PhoneNumber = "0956789012",

                    AccountNumber = "5678901234",

                    VerificationStatus = "Pending",

                    RoleID = lanlordRole.RoleID,

                    DateCreated = DateTime.UtcNow.AddDays(-20)

                },

                

                // Admins

                new User

                {

                    FullName = "Admin Quản Trị",

                    Email = "admin@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),

                    RoleID = adminRole.RoleID,

                    LastLogin = DateTime.UtcNow.AddDays(-5),

                    DateCreated = DateTime.UtcNow.AddDays(-30)

                },

                new User

                {

                    FullName = "Admin Hệ Thống",

                    Email = "admin2@example.com",

                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),

                    RoleID = adminRole.RoleID,

                    LastLogin = DateTime.UtcNow.AddDays(-3),

                    DateCreated = DateTime.UtcNow.AddDays(-28)

                },

                // Staffs
                new User
                {
                    FullName = "Staff Hỗ Trợ",
                    Email = "staff1@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Staff123!"),
                    RoleID = staffRole.RoleID,
                    LastLogin = DateTime.UtcNow.AddDays(-2),
                    DateCreated = DateTime.UtcNow.AddDays(-20)
                }

            };



            await userContext.Users.AddRangeAsync(users);

            await userContext.SaveChangesAsync();

        }

    }

}

