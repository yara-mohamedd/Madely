using Microsoft.AspNetCore.Identity;

namespace Madely.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole<int>> roleManager)
        {
            string[] roles =
            {
                "Admin",
                "Seller",
                "Customer"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(
                        new IdentityRole<int>(role));
                }
            }
        }
    }
}