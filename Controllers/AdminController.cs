using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoginSystem.Models;
using LoginSystem.Services;
using LoginSystem.Models.ViewModels;

namespace LoginSystem.Controllers;

/// <summary>
/// Controller for administrative functions including user management,
/// role assignments, and JIT access management
/// </summary>
[Authorize(Policy = "RequireAdmin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJitAccessService _jitAccessService;
    private readonly ApplicationDbContext _dbContext;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IJitAccessService jitAccessService,
        ApplicationDbContext dbContext,
        ILogger<AdminController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jitAccessService = jitAccessService;
        _dbContext = dbContext;
        _logger = logger;
    }

    #region Dashboard

    /// <summary>
    /// Admin dashboard with overview
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var viewModel = new AdminDashboardViewModel
        {
            TotalUsers = await _userManager.Users.CountAsync(),
            PendingJitRequests = await _dbContext.JitAccessRequests
                .CountAsync(r => r.Status == JitRequestStatus.Pending),
            ActiveJitAssignments = await _dbContext.JitRoleAssignments
                .CountAsync(j => j.IsActive && j.ExpiresAt > DateTime.UtcNow),
            RecentUsers = await _userManager.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }

    #endregion

    #region User Management

    /// <summary>
    /// List all users with their roles
    /// </summary>
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userViewModels = new List<UserWithRolesViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userViewModels.Add(new UserWithRolesViewModel
            {
                User = user,
                Roles = roles.ToList(),
                ActiveJitRoles = await _jitAccessService.GetActiveAssignmentsAsync(user.Id)
            });
        }

        return View(userViewModels);
    }

    /// <summary>
    /// View and edit a specific user's roles
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EditUserRoles(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var allRoles = await _roleManager.Roles.ToListAsync();
        var activeJitRoles = await _jitAccessService.GetActiveAssignmentsAsync(id);

        var viewModel = new EditUserRolesViewModel
        {
            UserId = user.Id,
            UserEmail = user.Email ?? "",
            UserName = user.FullName,
            CurrentRoles = currentRoles.ToList(),
            AvailableRoles = allRoles.Select(r => r.Name!).ToList(),
            ActiveJitAssignments = activeJitRoles,
            OrganizationalRole = user.OrganizationalRole
        };

        return View(viewModel);
    }

    /// <summary>
    /// Update user's permanent roles
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUserRoles(string userId, List<string> selectedRoles)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);

        // Remove roles that are no longer selected
        var rolesToRemove = currentRoles.Where(r => !selectedRoles.Contains(r)).ToList();
        foreach (var role in rolesToRemove)
        {
            await _userManager.RemoveFromRoleAsync(user, role);
            _logger.LogInformation("Removed role {Role} from user {UserEmail}", role, user.Email);
        }

        // Add new roles
        var rolesToAdd = selectedRoles.Where(r => !currentRoles.Contains(r)).ToList();
        foreach (var role in rolesToAdd)
        {
            await _userManager.AddToRoleAsync(user, role);
            _logger.LogInformation("Added role {Role} to user {UserEmail}", role, user.Email);
        }

        // Update organizational role based on highest org role
        var orgRole = selectedRoles
            .Where(r => RoleDefinitions.IsOrganizationalRole(r))
            .OrderByDescending(r => RoleDefinitions.Organizational.GetHierarchyLevel(r))
            .FirstOrDefault();
        
        if (user.OrganizationalRole != orgRole)
        {
            user.OrganizationalRole = orgRole;
            await _userManager.UpdateAsync(user);
        }

        TempData["SuccessMessage"] = $"Roles updated for {user.Email}";
        return RedirectToAction(nameof(Users));
    }

    /// <summary>
    /// Set a user's organizational role
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetOrganizationalRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        if (!RoleDefinitions.IsOrganizationalRole(roleName))
        {
            TempData["ErrorMessage"] = "Invalid organizational role";
            return RedirectToAction(nameof(EditUserRoles), new { id = userId });
        }

        // Remove existing organizational roles
        foreach (var orgRole in RoleDefinitions.Organizational.All)
        {
            if (await _userManager.IsInRoleAsync(user, orgRole))
            {
                await _userManager.RemoveFromRoleAsync(user, orgRole);
            }
        }

        // Add the new organizational role
        await _userManager.AddToRoleAsync(user, roleName);
        user.OrganizationalRole = roleName;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("Set organizational role {Role} for user {UserEmail}", roleName, user.Email);
        TempData["SuccessMessage"] = $"Organizational role set to {RoleDefinitions.GetDisplayName(roleName)}";
        
        return RedirectToAction(nameof(EditUserRoles), new { id = userId });
    }

    #endregion

    #region JIT Access Management

    /// <summary>
    /// View pending JIT access requests
    /// </summary>
    public async Task<IActionResult> JitRequests()
    {
        var requests = await _jitAccessService.GetPendingRequestsAsync();
        return View(requests);
    }

    /// <summary>
    /// View all active JIT assignments
    /// </summary>
    public async Task<IActionResult> ActiveJitAccess()
    {
        var assignments = await _jitAccessService.GetAllActiveAssignmentsAsync();
        return View(assignments);
    }

    /// <summary>
    /// Approve a JIT access request
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveJitRequest(int requestId, string? notes)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return Unauthorized();

        var assignment = await _jitAccessService.ApproveRequestAsync(requestId, currentUser.Id, notes);
        
        if (assignment != null)
        {
            TempData["SuccessMessage"] = $"JIT access approved. Role will expire at {assignment.ExpiresAt:g}";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to approve JIT request";
        }

        return RedirectToAction(nameof(JitRequests));
    }

    /// <summary>
    /// Deny a JIT access request
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DenyJitRequest(int requestId, string? notes)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return Unauthorized();

        await _jitAccessService.DenyRequestAsync(requestId, currentUser.Id, notes);
        TempData["SuccessMessage"] = "JIT request denied";

        return RedirectToAction(nameof(JitRequests));
    }

    /// <summary>
    /// Revoke an active JIT assignment
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RevokeJitAccess(int assignmentId)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return Unauthorized();

        await _jitAccessService.RevokeAccessAsync(assignmentId, currentUser.Id);
        TempData["SuccessMessage"] = "JIT access revoked";

        return RedirectToAction(nameof(ActiveJitAccess));
    }

    /// <summary>
    /// Grant JIT access directly (without request)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GrantJitAccess(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return NotFound();

        var viewModel = new GrantJitAccessViewModel
        {
            UserId = userId,
            UserEmail = user.Email ?? "",
            UserName = user.FullName,
            AvailableRoles = RoleDefinitions.GetResourceRoles().ToList()
        };

        return View(viewModel);
    }

    /// <summary>
    /// Grant JIT access directly (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GrantJitAccess(GrantJitAccessViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableRoles = RoleDefinitions.GetResourceRoles().ToList();
            return View(model);
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return Unauthorized();

        var assignment = await _jitAccessService.GrantDirectAccessAsync(
            model.UserId,
            model.SelectedRole,
            model.DurationMinutes,
            currentUser.Id,
            model.Reason);

        if (assignment != null)
        {
            TempData["SuccessMessage"] = $"JIT access granted. Role will expire at {assignment.ExpiresAt:g}";
            return RedirectToAction(nameof(EditUserRoles), new { id = model.UserId });
        }

        TempData["ErrorMessage"] = "Failed to grant JIT access";
        return RedirectToAction(nameof(Users));
    }

    #endregion

    #region Role Management

    /// <summary>
    /// View all roles
    /// </summary>
    [Authorize(Policy = "RequireSuperAdmin")]
    public async Task<IActionResult> Roles()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var roleViewModels = new List<RoleViewModel>();

        foreach (var role in roles)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            roleViewModels.Add(new RoleViewModel
            {
                RoleName = role.Name!,
                DisplayName = RoleDefinitions.GetDisplayName(role.Name!),
                Category = RoleDefinitions.GetCategory(role.Name!),
                UserCount = usersInRole.Count,
                IsOrganizational = RoleDefinitions.IsOrganizationalRole(role.Name!),
                IsResourceSpecific = RoleDefinitions.IsResourceRole(role.Name!)
            });
        }

        return View(roleViewModels.OrderBy(r => r.Category).ThenBy(r => r.DisplayName));
    }

    #endregion
}
