using Microsoft.EntityFrameworkCore;
using LoginSystem.Models;

namespace LoginSystem.Services;

/// <summary>
/// Background service that periodically cleans up expired JIT role assignments
/// and marks them as inactive. This implements the automatic revocation of 
/// Just-in-Time privileges after they expire.
/// </summary>
public class JitCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<JitCleanupService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1); // Check every minute

    public JitCleanupService(IServiceProvider serviceProvider, ILogger<JitCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("JIT Cleanup Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredAssignmentsAsync();
                await CleanupExpiredRequestsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during JIT cleanup");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("JIT Cleanup Service stopped");
    }

    /// <summary>
    /// Deactivate expired JIT role assignments and remove the actual role
    /// </summary>
    private async Task CleanupExpiredAssignmentsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>>();

        var expiredAssignments = await dbContext.JitRoleAssignments
            .Where(j => j.IsActive && j.ExpiresAt <= DateTime.UtcNow)
            .Include(j => j.User)
            .ToListAsync();

        if (expiredAssignments.Count == 0)
            return;

        _logger.LogInformation("Found {Count} expired JIT assignments to clean up", expiredAssignments.Count);

        foreach (var assignment in expiredAssignments)
        {
            assignment.IsActive = false;

            // Remove the actual role from the user
            if (assignment.User != null)
            {
                var isInRole = await userManager.IsInRoleAsync(assignment.User, assignment.RoleName);
                if (isInRole)
                {
                    // Check if user has another active assignment for this role
                    var hasOtherActiveAssignment = await dbContext.JitRoleAssignments
                        .AnyAsync(j => j.UserId == assignment.UserId 
                            && j.RoleName == assignment.RoleName 
                            && j.Id != assignment.Id 
                            && j.IsActive 
                            && j.ExpiresAt > DateTime.UtcNow);

                    if (!hasOtherActiveAssignment)
                    {
                        await userManager.RemoveFromRoleAsync(assignment.User, assignment.RoleName);
                        _logger.LogInformation(
                            "Removed expired JIT role {RoleName} from user {UserEmail}",
                            assignment.RoleName, assignment.User.Email);
                    }
                }
            }
        }

        await dbContext.SaveChangesAsync();
    }

    /// <summary>
    /// Mark old pending JIT requests as expired
    /// </summary>
    private async Task CleanupExpiredRequestsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Expire pending requests older than 24 hours
        var expirationThreshold = DateTime.UtcNow.AddHours(-24);

        var expiredRequests = await dbContext.JitAccessRequests
            .Where(r => r.Status == JitRequestStatus.Pending && r.RequestedAt < expirationThreshold)
            .ToListAsync();

        if (expiredRequests.Count == 0)
            return;

        foreach (var request in expiredRequests)
        {
            request.Status = JitRequestStatus.Expired;
        }

        await dbContext.SaveChangesAsync();
        _logger.LogInformation("Marked {Count} pending JIT requests as expired", expiredRequests.Count);
    }
}
