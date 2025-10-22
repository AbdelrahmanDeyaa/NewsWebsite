using Microsoft.AspNetCore.Identity;
using NewsWebsite.Models;

namespace NewsWebsite.Data
{
    public class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles
            string[] roleNames = { "Admin", "Editor", "User" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Create admin user
            var adminUser = new ApplicationUser
            {
                UserName = "admin@news.com",
                Email = "admin@news.com",
                FullName = "System Administrator",
                JoinDate = DateTime.Now
            };

            string adminPassword = "Admin123!";
            var user = await userManager.FindByEmailAsync(adminUser.Email);

            if (user == null)
            {
                var createPowerUser = await userManager.CreateAsync(adminUser, adminPassword);
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create editor user
            var editorUser = new ApplicationUser
            {
                UserName = "editor@news.com",
                Email = "editor@news.com",
                FullName = "News Editor",
                JoinDate = DateTime.Now
            };

            string editorPassword = "Editor123!";
            var existingEditor = await userManager.FindByEmailAsync(editorUser.Email);

            if (existingEditor == null)
            {
                var createEditorUser = await userManager.CreateAsync(editorUser, editorPassword);
                if (createEditorUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(editorUser, "Editor");
                }
            }


            // Seed categories
            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                new Category { Name = "Technology", Description = "Latest tech news", Color = "#007bff" },
                new Category { Name = "Politics", Description = "Political news and analysis", Color = "#dc3545" },
                new Category { Name = "Sports", Description = "Sports news and updates", Color = "#28a745" },
                new Category { Name = "Entertainment", Description = "Entertainment news", Color = "#ffc107" },
                new Category { Name = "Business", Description = "Business and finance", Color = "#6f42c1" }
            };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // Seed team members
            if (!context.TeamMembers.Any())
            {
                var teamMembers = new[]
                {
                new TeamMember { Name = "John Doe", Role = "Editor-in-Chief", Email = "john@news.com", DisplayOrder = 1, IsActive = true },
                new TeamMember { Name = "Jane Smith", Role = "Senior Reporter", Email = "jane@news.com", DisplayOrder = 2, IsActive = true },
                new TeamMember { Name = "Mike Johnson", Role = "Sports Editor", Email = "mike@news.com", DisplayOrder = 3, IsActive = true }
            };

                await context.TeamMembers.AddRangeAsync(teamMembers);
                await context.SaveChangesAsync();
            }
        }
    }
}
