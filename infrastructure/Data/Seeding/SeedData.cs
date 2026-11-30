using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domin.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace infrastructure.Data.Seeding
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<AppUser>>();

            string[] roles = new[] { "Admin", "User" };
            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var role = new IdentityRole(roleName);
                    await roleManager.CreateAsync(role);
                }
            }

            // Bootstrap credentials must be supplied through environment/configuration,
            // never committed as a known password.
            var adminEmail = configuration["SeedAdmin:Email"];
            var adminPassword = configuration["SeedAdmin:Password"];
            var adminFullName = "AdminSystem";
            var legacyAdminEmail = "admin@example.com";
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");
            var legacyAdmin = await userManager.FindByEmailAsync(legacyAdminEmail);

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("Admin bootstrap skipped because SeedAdmin:Email and SeedAdmin:Password are not configured.");
                if (legacyAdmin != null)
                {
                    await userManager.SetLockoutEnabledAsync(legacyAdmin, true);
                    await userManager.SetLockoutEndDateAsync(legacyAdmin, DateTimeOffset.MaxValue);
                    logger.LogWarning("The legacy admin account {Email} was locked. Configure SeedAdmin credentials to provision an administrator.", legacyAdminEmail);
                }
                return;
            }

            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true, 
                    FullName = adminFullName
                };

                var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (createResult.Succeeded)
                {
                   
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    
                    foreach (var err in createResult.Errors)
                    {
                        Console.WriteLine($"Seed Error: {err.Code} - {err.Description}");
                    }
                }
            }
            else
            {
                if (string.Equals(existingAdmin.Email, legacyAdminEmail, StringComparison.OrdinalIgnoreCase))
                {
                    var resetToken = await userManager.GeneratePasswordResetTokenAsync(existingAdmin);
                    var resetResult = await userManager.ResetPasswordAsync(existingAdmin, resetToken, adminPassword);
                    if (!resetResult.Succeeded)
                    {
                        await userManager.SetLockoutEnabledAsync(existingAdmin, true);
                        await userManager.SetLockoutEndDateAsync(existingAdmin, DateTimeOffset.MaxValue);
                        foreach (var error in resetResult.Errors)
                            logger.LogError("Could not reset the legacy admin password: {Code} - {Description}", error.Code, error.Description);
                        return;
                    }
                }

                if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
                {
                    await userManager.AddToRoleAsync(existingAdmin, "Admin");
                }
            }

            if (legacyAdmin != null && !string.Equals(adminEmail, legacyAdminEmail, StringComparison.OrdinalIgnoreCase))
            {
                await userManager.SetLockoutEnabledAsync(legacyAdmin, true);
                await userManager.SetLockoutEndDateAsync(legacyAdmin, DateTimeOffset.MaxValue);
            }
        }
    }
}
