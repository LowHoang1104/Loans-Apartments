using LabService.Models;
using Microsoft.EntityFrameworkCore;

namespace LabService.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            // Seed Houses
            await SeedHousesAsync(services);
            
            // Seed Comments
            await SeedCommentsAsync(services);
        }

        private static async Task SeedHousesAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<HousesContext>();
            
            // Kiểm tra xem đã có data chưa
            if (await context.Houses.AnyAsync())
            {
                return; // Đã có data, không seed lại
            }

            // Giả sử có 5 Lanlords với ID từ 1-5 (đã được seed trong LabAuth)
            var houses = new List<House>
            {
                new House
                {
                    LanlordID = 1, // Nguyễn Văn Chủ Nhà
                    Address = "123 Đường Nguyễn Huệ, Quận 1",
                    City = "Hồ Chí Minh",
                    Price = 5000000,
                    Area = 30,
                    Description = "Phòng trọ đẹp, gần trung tâm, đầy đủ tiện nghi",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-20)
                },
                new House
                {
                    LanlordID = 1,
                    Address = "456 Đường Lê Lợi, Quận 1",
                    City = "Hồ Chí Minh",
                    Price = 6000000,
                    Area = 35,
                    Description = "Phòng trọ mới, có điều hòa, wifi miễn phí",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-18)
                },
                new House
                {
                    LanlordID = 2, // Trần Thị Chủ Nhà
                    Address = "789 Đường Trần Hưng Đạo, Quận 5",
                    City = "Hồ Chí Minh",
                    Price = 4500000,
                    Area = 25,
                    Description = "Phòng trọ giá rẻ, phù hợp sinh viên",
                    Status = "Rented",
                    DatePosted = DateTime.UtcNow.AddDays(-15)
                },
                new House
                {
                    LanlordID = 2,
                    Address = "321 Đường Nguyễn Trãi, Quận 5",
                    City = "Hồ Chí Minh",
                    Price = 5500000,
                    Area = 32,
                    Description = "Phòng trọ sạch sẽ, yên tĩnh, gần trường học",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-12)
                },
                new House
                {
                    LanlordID = 3, // Lê Văn Chủ Nhà
                    Address = "654 Đường Võ Văn Tần, Quận 3",
                    City = "Hồ Chí Minh",
                    Price = 7000000,
                    Area = 40,
                    Description = "Phòng trọ cao cấp, đầy đủ nội thất",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-10)
                },
                new House
                {
                    LanlordID = 4, // Phạm Thị Chủ Nhà
                    Address = "987 Đường Điện Biên Phủ, Quận Bình Thạnh",
                    City = "Hồ Chí Minh",
                    Price = 4800000,
                    Area = 28,
                    Description = "Phòng trọ tiện lợi, gần chợ, siêu thị",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-8)
                },
                new House
                {
                    LanlordID = 4,
                    Address = "147 Đường Xô Viết Nghệ Tĩnh, Quận Bình Thạnh",
                    City = "Hồ Chí Minh",
                    Price = 5200000,
                    Area = 30,
                    Description = "Phòng trọ mới xây, đẹp, giá hợp lý",
                    Status = "Rented",
                    DatePosted = DateTime.UtcNow.AddDays(-5)
                },
                new House
                {
                    LanlordID = 5, // Hoàng Văn Chủ Nhà
                    Address = "258 Đường Phạm Văn Đồng, Quận Thủ Đức",
                    City = "Hồ Chí Minh",
                    Price = 4000000,
                    Area = 24,
                    Description = "Phòng trọ giá rẻ, phù hợp người mới đi làm",
                    Status = "Available",
                    DatePosted = DateTime.UtcNow.AddDays(-3)
                }
            };

            await context.Houses.AddRangeAsync(houses);
            await context.SaveChangesAsync();
        }

        private static async Task SeedCommentsAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<CommentsContext>();
            
            // Kiểm tra xem đã có data chưa
            if (await context.Comments.AnyAsync())
            {
                return; // Đã có data, không seed lại
            }

            // Giả sử có 5 Users với ID từ 1-5 (đã được seed trong LabAuth)
            // Giả sử có 8 Houses với ID từ 1-8 (vừa seed ở trên)
            var comments = new List<Comment>
            {
                new Comment
                {
                    UserID = 1, // Nguyễn Văn An
                    HouseID = 1,
                    Rating = 5,
                    Content = "Phòng trọ rất đẹp, chủ nhà nhiệt tình, giá cả hợp lý. Rất hài lòng!",
                    DatePosted = DateTime.UtcNow.AddDays(-15)
                },
                new Comment
                {
                    UserID = 2, // Trần Thị Bình
                    HouseID = 1,
                    Rating = 4,
                    Content = "Phòng ổn, vị trí tốt, nhưng hơi ồn một chút vào buổi tối.",
                    DatePosted = DateTime.UtcNow.AddDays(-12)
                },
                new Comment
                {
                    UserID = 3, // Lê Văn Cường
                    HouseID = 2,
                    Rating = 5,
                    Content = "Phòng mới, sạch sẽ, đầy đủ tiện nghi. Điều hòa hoạt động tốt.",
                    DatePosted = DateTime.UtcNow.AddDays(-10)
                },
                new Comment
                {
                    UserID = 1,
                    HouseID = 2,
                    Rating = 4,
                    Content = "Phòng đẹp nhưng giá hơi cao so với khu vực.",
                    DatePosted = DateTime.UtcNow.AddDays(-8)
                },
                new Comment
                {
                    UserID = 4, // Phạm Thị Dung
                    HouseID = 4,
                    Rating = 5,
                    Content = "Phòng rất sạch sẽ, yên tĩnh, phù hợp để học tập. Chủ nhà rất tốt!",
                    DatePosted = DateTime.UtcNow.AddDays(-6)
                },
                new Comment
                {
                    UserID = 2,
                    HouseID = 5,
                    Rating = 5,
                    Content = "Phòng cao cấp, đầy đủ nội thất, giá cả hợp lý với chất lượng.",
                    DatePosted = DateTime.UtcNow.AddDays(-4)
                },
                new Comment
                {
                    UserID = 5, // Hoàng Văn Em
                    HouseID = 6,
                    Rating = 4,
                    Content = "Phòng tiện lợi, gần chợ và siêu thị, rất thuận tiện cho sinh hoạt.",
                    DatePosted = DateTime.UtcNow.AddDays(-2)
                },
                new Comment
                {
                    UserID = 3,
                    HouseID = 8,
                    Rating = 3,
                    Content = "Phòng giá rẻ nhưng hơi xa trung tâm, phù hợp người có xe máy.",
                    DatePosted = DateTime.UtcNow.AddDays(-1)
                }
            };

            await context.Comments.AddRangeAsync(comments);
            await context.SaveChangesAsync();
        }
    }
}

