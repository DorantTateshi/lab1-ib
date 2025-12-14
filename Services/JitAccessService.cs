using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LoginSystem.Models;

namespace LoginSystem.Services;

/// <summary>
/// Service for managing Just-in-Time access requests and role assignments
/// </summary>
public interface IJitAccessService
{
    Task<JitAccessRequest> CreateRequestAsync(string userId, string roleName, int durationMinutes, string justification);
    Task<JitRoleAssignment?> ApproveRequestAsync(int requestId, string adminId, string? notes = null);
    Task DenyRequestAsync(int requestId, string adminId, string? notes = null);
    Task<JitRoleAssignment?> GrantDirectAccessAsync(string userId, string roleName, int durationMinutes, string adminId, string? reason = null);
    Task RevokeAccessAsync(int assignmentId, string adminId);
    Task<List<JitRoleAssignment>> GetActiveAssignmentsAsync(string userId);
    Task<List<JitRoleAssignment>> GetAllActiveAssignmentsAsync();
    Task<List<JitAccessRequest>> GetPendingRequestsAsync();
    Task<List<JitAccessRequest>> GetUserRequestsAsync(string userId);
    Task<bool> HasActiveJitRoleAsync(string userId, string roleName);
}

public class JitAccessService : IJitAccessService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<JitAccessService> _logger;

    public JitAccessService(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ILogger<JitAccessService> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// Create a new JIT access request
    /// </summary>
    public async Task<JitAccessRequest> CreateRequestAsync(
        string userId, string roleName, int durationMinutes, string justification)
    {
        // Validate role is a resource role (JIT is only for resource-specific roles)
        if (!RoleDefinitions.IsResourceRole(roleName))
        {
            throw new ArgumentException($"Role '{roleName}' is not eligible for JIT access. Only resource-specific roles can be requested.");
        }

        var request = new JitAccessRequest
        {
            RequesterId = userId,
            RequestedRoleName = roleName,
            RequestedDurationMinutes = durationMinutes,
            Justification = justification,
            RequestedAt = DateTime.UtcNow,
            Status = JitRequestStatus.Pending
        };

        _dbContext.JitAccessRequests.Add(request);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "JIT access request created: User {UserId} requested {RoleName} for {Duration} minutes",
            userId, roleName, durationMinutes);

        return request;
    }

    /// <summary>
    /// Approve a JIT access request and grant the temporary role
    /// </summary>
    public async Task<JitRoleAssignment?> ApproveRequestAsync(int requestId, string adminId, string? notes = null)
    {
        var request = await _dbContext.JitAccessRequests
            .Include(r => r.Requester)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null || request.Status != JitRequestStatus.Pending)
            return null;

        // Grant the access
        var assignment = await GrantDirectAccessAsync(
            request.RequesterId,
            request.RequestedRoleName,
            request.RequestedDurationMinutes,
            adminId,
            request.Justification);

        if (assignment != null)
        {
            request.Status = JitRequestStatus.Approved;
            request.ReviewedById = adminId;
            request.ReviewedAt = DateTime.UtcNow;
            request.ReviewNotes = notes;
            request.JitAssignmentId = assignment.Id;

            await _dbContext.SaveChangesAsync();

            _logger.LogInformation(
                "JIT request {RequestId} approved by {AdminId}: {RoleName} for {UserEmail}",
                requestId, adminId, request.RequestedRoleName, request.Requester?.Email);
        }

        return assignment;
    }

    /// <summary>
    /// Deny a JIT access request
    /// </summary>
    public async Task DenyRequestAsync(int requestId, string adminId, string? notes = null)
    {
        var request = await _dbContext.JitAccessRequests.FindAsync(requestId);
        if (request == null || request.Status != JitRequestStatus.Pending)
            return;

        request.Status = JitRequestStatus.Denied;
        request.ReviewedById = adminId;
        request.ReviewedAt = DateTime.UtcNow;
        request.ReviewNotes = notes;

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation("JIT request {RequestId} denied by {AdminId}", requestId, adminId);
    }

    /// <summary>
    /// Directly grant JIT access without a request (for admins)
    /// </summary>
    public async Task<JitRoleAssignment?> GrantDirectAccessAsync(
        string userId, string roleName, int durationMinutes, string adminId, string? reason = null)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return null;

        var expiresAt = DateTime.UtcNow.AddMinutes(durationMinutes);

        var assignment = new JitRoleAssignment
        {
            UserId = userId,
            RoleName = roleName,
            GrantedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt,
            Reason = reason,
            ApprovedById = adminId,
            IsActive = true
        };

        _dbContext.JitRoleAssignments.Add(assignment);

        // Actually add the role to the user
        if (!await _userManager.IsInRoleAsync(user, roleName))
        {
            await _userManager.AddToRoleAsync(user, roleName);
        }

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "JIT access granted: {RoleName} to {UserEmail} until {ExpiresAt} (granted by {AdminId})",
            roleName, user.Email, expiresAt, adminId);

        return assignment;
    }

    /// <summary>
    /// Revoke a JIT access assignment early
    /// </summary>
    public async Task RevokeAccessAsync(int assignmentId, string adminId)
    {
        var assignment = await _dbContext.JitRoleAssignments
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == assignmentId);

        if (assignment == null || !assignment.IsActive)
            return;

        assignment.IsActive = false;
        assignment.RevokedById = adminId;
        assignment.RevokedAt = DateTime.UtcNow;

        // Check if user has another active assignment for this role
        var hasOtherActiveAssignment = await _dbContext.JitRoleAssignments
            .AnyAsync(j => j.UserId == assignment.UserId
                && j.RoleName == assignment.RoleName
                && j.Id != assignmentId
                && j.IsActive
                && j.ExpiresAt > DateTime.UtcNow);

        if (!hasOtherActiveAssignment && assignment.User != null)
        {
            await _userManager.RemoveFromRoleAsync(assignment.User, assignment.RoleName);
        }

        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "JIT access revoked: {RoleName} from {UserEmail} by {AdminId}",
            assignment.RoleName, assignment.User?.Email, adminId);
    }

    /// <summary>
    /// Get all active JIT assignments for a user
    /// </summary>
    public async Task<List<JitRoleAssignment>> GetActiveAssignmentsAsync(string userId)
    {
        return await _dbContext.JitRoleAssignments
            .Where(j => j.UserId == userId && j.IsActive && j.ExpiresAt > DateTime.UtcNow)
            .OrderBy(j => j.ExpiresAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get all active JIT assignments (for admin view)
    /// </summary>
    public async Task<List<JitRoleAssignment>> GetAllActiveAssignmentsAsync()
    {
        return await _dbContext.JitRoleAssignments
            .Where(j => j.IsActive && j.ExpiresAt > DateTime.UtcNow)
            .Include(j => j.User)
            .Include(j => j.ApprovedBy)
            .OrderBy(j => j.ExpiresAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get all pending JIT requests
    /// </summary>
    public async Task<List<JitAccessRequest>> GetPendingRequestsAsync()
    {
        return await _dbContext.JitAccessRequests
            .Where(r => r.Status == JitRequestStatus.Pending)
            .Include(r => r.Requester)
            .OrderBy(r => r.RequestedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Get all JIT requests for a specific user
    /// </summary>
    public async Task<List<JitAccessRequest>> GetUserRequestsAsync(string userId)
    {
        return await _dbContext.JitAccessRequests
            .Where(r => r.RequesterId == userId)
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Check if a user has an active JIT role
    /// </summary>
    public async Task<bool> HasActiveJitRoleAsync(string userId, string roleName)
    {
        return await _dbContext.JitRoleAssignments
            .AnyAsync(j => j.UserId == userId
                && j.RoleName == roleName
                && j.IsActive
                && j.ExpiresAt > DateTime.UtcNow);
    }
}
