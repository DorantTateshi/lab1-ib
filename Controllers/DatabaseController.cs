using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginSystem.Models;

namespace LoginSystem.Controllers;

/// <summary>
/// Controller for database operations - demonstrates resource-specific role access
/// This is a sensitive resource requiring proper authorization
/// </summary>
[Authorize]
public class DatabaseController : Controller
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<DatabaseController> _logger;

    public DatabaseController(
        ApplicationDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        ILogger<DatabaseController> logger)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// Database overview - requires Database.Reader or higher
    /// </summary>
    [Authorize(Policy = "CanReadDatabase")]
    public async Task<IActionResult> Index()
    {
        var stats = new DatabaseStatsViewModel
        {
            TotalUsers = await _userManager.Users.CountAsync(),
            TotalRoles = await _dbContext.Roles.CountAsync(),
            TotalJitAssignments = await _dbContext.JitRoleAssignments.CountAsync(),
            TotalJitRequests = await _dbContext.JitAccessRequests.CountAsync(),
            ActiveJitAssignments = await _dbContext.JitRoleAssignments
                .CountAsync(j => j.IsActive && j.ExpiresAt > DateTime.UtcNow)
        };

        var canWrite = User.IsInRole(RoleDefinitions.Database.Writer) || 
                       User.IsInRole(RoleDefinitions.Database.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);
        var canAdmin = User.IsInRole(RoleDefinitions.Database.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);

        ViewBag.CanWrite = canWrite;
        ViewBag.CanAdmin = canAdmin;

        return View(stats);
    }

    /// <summary>
    /// View users table - requires Database.Reader
    /// </summary>
    [Authorize(Policy = "CanReadDatabase")]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users
            .Select(u => new UserRowViewModel
            {
                Id = u.Id,
                Email = u.Email ?? "",
                FirstName = u.FirstName,
                LastName = u.LastName,
                IsEmailVerified = u.IsEmailVerified,
                OrganizationalRole = u.OrganizationalRole,
                Department = u.Department,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        var canWrite = User.IsInRole(RoleDefinitions.Database.Writer) || 
                       User.IsInRole(RoleDefinitions.Database.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);
        ViewBag.CanWrite = canWrite;

        return View(users);
    }

    /// <summary>
    /// View JIT assignments table
    /// </summary>
    [Authorize(Policy = "CanReadDatabase")]
    public async Task<IActionResult> JitAssignments()
    {
        var assignments = await _dbContext.JitRoleAssignments
            .Include(j => j.User)
            .OrderByDescending(j => j.GrantedAt)
            .Take(100)
            .ToListAsync();

        return View(assignments);
    }

    /// <summary>
    /// Execute query (simulation) - requires Database.Writer
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CanWriteDatabase")]
    public IActionResult Query()
    {
        return View();
    }

    /// <summary>
    /// Execute query (POST) - simulation only
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanWriteDatabase")]
    public async Task<IActionResult> Query(string query)
    {
        var user = await _userManager.GetUserAsync(User);
        _logger.LogWarning("Database query executed by {User}: {Query}", user?.Email, query);

        // This is a simulation - in real app, you would execute the query
        ViewBag.Result = $"Query executed successfully (simulation). Logged at {DateTime.UtcNow:g}";
        ViewBag.Query = query;

        return View();
    }

    /// <summary>
    /// Database administration - requires Database.Admin
    /// </summary>
    [Authorize(Policy = "CanAdminDatabase")]
    public IActionResult Admin()
    {
        return View();
    }

    /// <summary>
    /// Cleanup expired JIT assignments - requires Database.Admin
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanAdminDatabase")]
    public async Task<IActionResult> CleanupExpired()
    {
        var user = await _userManager.GetUserAsync(User);
        
        var expiredCount = await _dbContext.JitRoleAssignments
            .Where(j => j.IsActive && j.ExpiresAt <= DateTime.UtcNow)
            .ExecuteUpdateAsync(s => s.SetProperty(j => j.IsActive, false));

        _logger.LogInformation("Manual cleanup by {User}: {Count} expired JIT assignments deactivated", 
            user?.Email, expiredCount);

        TempData["SuccessMessage"] = $"Cleaned up {expiredCount} expired JIT assignments";
        return RedirectToAction(nameof(Admin));
    }
}

public class DatabaseStatsViewModel
{
    public int TotalUsers { get; set; }
    public int TotalRoles { get; set; }
    public int TotalJitAssignments { get; set; }
    public int TotalJitRequests { get; set; }
    public int ActiveJitAssignments { get; set; }
}

public class UserRowViewModel
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsEmailVerified { get; set; }
    public string? OrganizationalRole { get; set; }
    public string? Department { get; set; }
    public DateTime CreatedAt { get; set; }
}
