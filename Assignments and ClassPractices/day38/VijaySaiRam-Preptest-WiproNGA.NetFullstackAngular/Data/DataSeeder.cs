using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using YourNamespace.Models;

namespace YourNamespace.Data
{
    public static class DataSeeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Roles
            var roles = new[] { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Admin user
            var adminEmail = "admin@example.com";
            var adminUser = await userManager.FindByNameAsync("Vijay");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "Vijay",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Admin User"
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Regular user
            var user1 = await userManager.FindByNameAsync("user1");
            if (user1 == null)
            {
                user1 = new ApplicationUser
                {
                    UserName = "user1",
                    Email = "user1@example.com",
                    EmailConfirmed = true,
                    FullName = "Regular User"
                };
                var result = await userManager.CreateAsync(user1, "User@123"); // sample password
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user1, "User");
                }
            }
        }
    }
}
