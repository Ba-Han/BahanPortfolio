using Microsoft.AspNetCore.Identity;

namespace BahanPortfolio.API.Data
{
	public static class AdminSeeder
	{
		public static async Task SeedAsync(IServiceProvider services)
		{
			var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
			var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

			const string adminRole = "Admin";
			const string adminUsername = "admin";
			const string adminPassword = "P@ssw0rd";

			// Create Admin role if it doesn't exist
			if (!await roleManager.RoleExistsAsync(adminRole))
			{
				await roleManager.CreateAsync(new IdentityRole(adminRole));
			}

			// Find Admin user
			var adminUser = await userManager.FindByNameAsync(adminUsername);

			// Create Admin user if it doesn't exist
			if (adminUser == null)
			{
				adminUser = new IdentityUser
				{
					UserName = adminUsername
				};

				var result = await userManager.CreateAsync(adminUser, adminPassword);

				if (!result.Succeeded)
				{
					throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
				}
			}

			// Make sure Admin user has Admin role
			if (!await userManager.IsInRoleAsync(adminUser, adminRole))
			{
				var result = await userManager.AddToRoleAsync(adminUser, adminRole);

				if (!result.Succeeded)
				{
					throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
				}
			}
		}
	}
}
