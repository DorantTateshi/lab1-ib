using Microsoft.AspNetCore.Identity;
using LoginSystem.Models;

namespace LoginSystem.Services;

/// <summary>
/// Service to seed initial roles and optionally a default admin user
/// </summary>
public static class RoleSeeder
{
    /// <summary>
    /// Seed all defined roles into the database
    /// </summary>
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<RoleManager<IdentityRole>>>();
        
        logger.LogInformation("Starting role seeding...");
        
        var allRoles = RoleDefinitions.GetAllRoles().ToList();
        var createdCount = 0;
        var existingCount = 0;
        
        foreach (var roleName in allRoles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(roleName));
                if (result.Succeeded)
                {
                    createdCount++;
                    logger.LogInformation("Created role: {RoleName}", roleName);
                }
                else
                {
                    logger.LogError("Failed to create role {RoleName}: {Errors}", 
                        roleName, string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                existingCount++;
            }
        }
        
        logger.LogInformation("Role seeding complete. Created: {Created}, Already existed: {Existing}", 
            createdCount, existingCount);
    }
    
    /// <summary>
    /// Seed a default SuperAdmin user for initial setup
    /// </summary>
    public static async Task SeedDefaultAdminAsync(
        IServiceProvider serviceProvider, 
        string email = "admin@example.com",
        string password = "Admin123!")
    {
        using var scope = serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<UserManager<ApplicationUser>>>();
        
        var existingAdmin = await userManager.FindByEmailAsync(email);
        if (existingAdmin != null)
        {
            logger.LogInformation("Default admin user already exists: {Email}", email);
            
            // Ensure admin has the SuperAdmin role
            if (!await userManager.IsInRoleAsync(existingAdmin, RoleDefinitions.Organizational.SuperAdmin))
            {
                await userManager.AddToRoleAsync(existingAdmin, RoleDefinitions.Organizational.SuperAdmin);
                logger.LogInformation("Added SuperAdmin role to existing admin user");
            }
            return;
        }
        
        var adminUser = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = "System",
            LastName = "Administrator",
            IsEmailVerified = true,
            OrganizationalRole = RoleDefinitions.Organizational.SuperAdmin,
            Department = "IT Administration",
            CreatedAt = DateTime.UtcNow
        };
        
        var result = await userManager.CreateAsync(adminUser, password);
        if (result.Succeeded)
        {
            // Assign SuperAdmin role
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Organizational.SuperAdmin);
            
            // Also assign all resource-specific admin roles
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Documents.Admin);
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Reports.Admin);
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Database.Admin);
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Settings.Editor);
            await userManager.AddToRoleAsync(adminUser, RoleDefinitions.Audit.Admin);
            
            logger.LogInformation("Created default SuperAdmin user: {Email}", email);
        }
        else
        {
            logger.LogError("Failed to create default admin: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
}
