using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreLab.Models;

namespace StoreLab.Data;
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync("Admin")) await roles.CreateAsync(new IdentityRole("Admin"));
        if (!await roles.RoleExistsAsync("Customer")) await roles.CreateAsync(new IdentityRole("Customer"));
        var email = config["LAB_ADMIN_EMAIL"];
        var password = config["LAB_ADMIN_PASSWORD"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true,
                    FirstName = "Quản trị", LastName = "Viên", Age = 18 };
                var result = await users.CreateAsync(admin, password);
                if (!result.Succeeded) throw new InvalidOperationException("Mật khẩu quản trị không đạt quy tắc Identity: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            if (!await users.IsInRoleAsync(admin, "Admin")) await users.AddToRoleAsync(admin, "Admin");
        }
        if (await db.Categories.AnyAsync()) return;
        var cats = new[] { new Category { Name = "Laptop" }, new Category { Name = "Âm thanh" },
            new Category { Name = "Hình ảnh" }, new Category { Name = "Phụ kiện" } };
        db.Categories.AddRange(cats);
        await db.SaveChangesAsync();
        db.Products.AddRange(
            new Product { Name = "Laptop Aurora 14", Price = 16990000, Description = "Laptop mỏng nhẹ cho học tập và làm việc, màn hình sắc nét.", CategoryId = cats[0].Id, ImageUrl = "/images/laptop.svg" },
            new Product { Name = "Tai nghe Pulse One", Price = 1290000, Description = "Âm thanh rõ ràng, đệm tai êm và kết nối linh hoạt.", CategoryId = cats[1].Id, ImageUrl = "/images/headphones.svg" },
            new Product { Name = "Máy ảnh Moment X", Price = 8490000, Description = "Lưu giữ khoảnh khắc với thiết kế thân thiện.", CategoryId = cats[2].Id, ImageUrl = "/images/camera.svg" },
            new Product { Name = "Bàn phím Leaf 80", Price = 1690000, Description = "Gõ êm, bố cục gọn và phù hợp góc làm việc.", CategoryId = cats[3].Id, ImageUrl = "/images/keyboard.svg" });
        await db.SaveChangesAsync();
    }
}
