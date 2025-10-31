using Login.SZ.Server.Entities;
using Microsoft.AspNetCore.Identity;

namespace Login.SZ.Server.Data.Contexts
{
    public class StoreIdentityDbContextSeed
    {
        public static async Task SeedAppUserAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // First create the admin role if it doesn't exist
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Check if admin user exists
            var adminUser = await userManager.FindByEmailAsync("admin@example.com");

            if (adminUser == null)
            {
                // Create admin user
                var admin = new AppUser
                {
                    UserName = "admin@example.com",
                    Email = "admin@example.com",
                    EmailConfirmed = true,
                    DisplayName = "Admin User"
                };

                // Add the admin user with password
                var result = await userManager.CreateAsync(admin, "Admin@123");

                if (result.Succeeded)
                {
                    // Assign admin role to the user
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            // Add more roles if needed
            var roles = new[] { "User", "Manager" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}