using UserManagement.Domain.Entities;
namespace UserManagement.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static async Task SeedData(IApplicationBuilder applicationBuilder)
        {
            using var serviceScope = applicationBuilder.ApplicationServices.CreateScope();
            var context = serviceScope.ServiceProvider.GetRequiredService<AppDbContext>();
            try
            {
                // Kiểm tra nếu đã có dữ liệu thì không seed nữa
                if (context.Users.Any()) return;
                // 1. Tạo Roles
                var adminRole = new Role { Name = "Admin", Description = "Quản trị viên hệ thống" };
                var userRole = new Role { Name = "User", Description = "Người dùng thông thường" };
                context.Roles.AddRange(adminRole, userRole);
                await context.SaveChangesAsync();
                // 2. Tạo User Admin
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Roles = new List<Role> { adminRole }
                };
                context.Users.Add(adminUser);
                // 3. Tạo User mẫu để test phân trang
                for (int i = 1; i <= 10; i++)
                {
                    context.Users.Add(new User
                    {
                        Username = $"user{i}",
                        Email = $"user{i}@example.com",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddMinutes(-i),
                        Roles = new List<Role> { userRole }
                    });
                }
                await context.SaveChangesAsync();
                Console.WriteLine("--> Seed data thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Lỗi Seed Data: {ex.Message}");
            }
        }
    }
}