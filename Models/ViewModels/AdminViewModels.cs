using System.ComponentModel.DataAnnotations;
using LoginSystem.Models;

namespace LoginSystem.Models.ViewModels;

/// <summary>
/// Admin dashboard overview
/// </summary>
public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int PendingJitRequests { get; set; }
    public int ActiveJitAssignments { get; set; }
    public List<ApplicationUser> RecentUsers { get; set; } = new();
}

/// <summary>
/// User with their assigned roles
/// </summary>
public class UserWithRolesViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public List<string> Roles { get; set; } = new();
    public List<JitRoleAssignment> ActiveJitRoles { get; set; } = new();
    
    public string OrganizationalRoleDisplay => 
        string.IsNullOrEmpty(User.OrganizationalRole) 
            ? "None" 
            : RoleDefinitions.GetDisplayName(User.OrganizationalRole);
    
    public int ResourceRoleCount => Roles.Count(r => RoleDefinitions.IsResourceRole(r));
}

/// <summary>
/// Edit user roles form
/// </summary>
public class EditUserRolesViewModel
{
    public string UserId { get; set; } = null!;
    public string UserEmail { get; set; } = null!;
    public string? UserName { get; set; }
    public string? OrganizationalRole { get; set; }
    public List<string> CurrentRoles { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();
    public List<JitRoleAssignment> ActiveJitAssignments { get; set; } = new();
}

/// <summary>
/// Grant JIT access form
/// </summary>
public class GrantJitAccessViewModel
{
    public string UserId { get; set; } = null!;
    public string UserEmail { get; set; } = null!;
    public string? UserName { get; set; }
    
    [Required(ErrorMessage = "Please select a role")]
    public string SelectedRole { get; set; } = null!;
    
    [Required]
    [Range(15, 480, ErrorMessage = "Duration must be between 15 and 480 minutes")]
    [Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 60;
    
    [StringLength(500)]
    public string? Reason { get; set; }
    
    public List<string> AvailableRoles { get; set; } = new();
}

/// <summary>
/// Role information
/// </summary>
public class RoleViewModel
{
    public string RoleName { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string Category { get; set; } = null!;
    public int UserCount { get; set; }
    public bool IsOrganizational { get; set; }
    public bool IsResourceSpecific { get; set; }
}

/// <summary>
/// Request JIT access form
/// </summary>
public class RequestJitAccessViewModel
{
    [Required(ErrorMessage = "Please select a role")]
    [Display(Name = "Resource Role")]
    public string RequestedRoleName { get; set; } = null!;
    
    [Required]
    [Range(15, 480, ErrorMessage = "Duration must be between 15 minutes and 8 hours")]
    [Display(Name = "Duration (minutes)")]
    public int RequestedDurationMinutes { get; set; } = 60;
    
    [Required(ErrorMessage = "Please provide a justification")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Justification must be between 10 and 1000 characters")]
    [Display(Name = "Business Justification")]
    public string Justification { get; set; } = null!;
    
    public List<string> AvailableRoles { get; set; } = new();
}

/// <summary>
/// User's JIT access overview
/// </summary>
public class MyJitAccessViewModel
{
    public List<JitRoleAssignment> ActiveAssignments { get; set; } = new();
    public List<JitAccessRequest> MyRequests { get; set; } = new();
}
