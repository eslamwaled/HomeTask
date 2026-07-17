using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Task27Api.Data;
using Task27Api.Entities;

namespace Task27Api.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
            return;

        var admin = new User
        {
            Email = "admin@task27.com",
            UserName = "admin",
            Role = "Admin",
            YearsExperience = 10,
            Subscription = "premium"
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "Admin@123");

        var manager = new User
        {
            Email = "manager@task27.com",
            UserName = "manager",
            Role = "Manager",
            YearsExperience = 5,
            Subscription = "premium"
        };
        manager.PasswordHash = passwordHasher.HashPassword(manager, "Manager@123");

        var user = new User
        {
            Email = "user@task27.com",
            UserName = "user",
            Role = "User",
            YearsExperience = 1,
            Subscription = "free"
        };
        user.PasswordHash = passwordHasher.HashPassword(user, "User@123");

        await context.Users.AddRangeAsync(admin, manager, user);
        await context.SaveChangesAsync();
    }
}
