using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LoginSystem.Models;

namespace LoginSystem.Controllers;

/// <summary>
/// Controller for reports management - demonstrates resource-specific role access
/// </summary>
[Authorize]
public class ReportsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<ReportsController> _logger;

    // Sample reports for demonstration
    private static readonly List<SampleReport> _reports = new()
    {
        new SampleReport { Id = 1, Name = "Monthly Sales Summary", Type = "Sales", CreatedBy = "System", CreatedAt = DateTime.UtcNow.AddDays(-5), Status = "Completed" },
        new SampleReport { Id = 2, Name = "User Activity Report", Type = "Analytics", CreatedBy = "Admin", CreatedAt = DateTime.UtcNow.AddDays(-3), Status = "Completed" },
        new SampleReport { Id = 3, Name = "Security Incident Log", Type = "Security", CreatedBy = "Security Team", CreatedAt = DateTime.UtcNow.AddDays(-1), Status = "In Progress" },
        new SampleReport { Id = 4, Name = "Performance Metrics Q4", Type = "Performance", CreatedBy = "Operations", CreatedAt = DateTime.UtcNow.AddHours(-12), Status = "Completed" },
        new SampleReport { Id = 5, Name = "Employee Satisfaction Survey", Type = "HR", CreatedBy = "HR Team", CreatedAt = DateTime.UtcNow.AddHours(-6), Status = "Draft" }
    };

    public ReportsController(UserManager<ApplicationUser> userManager, ILogger<ReportsController> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// List all reports - requires Report.Viewer or higher
    /// </summary>
    [Authorize(Policy = "CanViewReports")]
    public IActionResult Index()
    {
        var canCreate = User.IsInRole(RoleDefinitions.Reports.Creator) || 
                        User.IsInRole(RoleDefinitions.Reports.Admin) ||
                        User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);
        var canAdmin = User.IsInRole(RoleDefinitions.Reports.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);

        ViewBag.CanCreate = canCreate;
        ViewBag.CanAdmin = canAdmin;

        return View(_reports);
    }

    /// <summary>
    /// View a specific report
    /// </summary>
    [Authorize(Policy = "CanViewReports")]
    public IActionResult View(int id)
    {
        var report = _reports.FirstOrDefault(r => r.Id == id);
        if (report == null)
            return NotFound();

        return View(report);
    }

    /// <summary>
    /// Create new report - requires Report.Creator or higher
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CanCreateReports")]
    public IActionResult Create()
    {
        return View(new SampleReport());
    }

    /// <summary>
    /// Create new report (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanCreateReports")]
    public async Task<IActionResult> Create(SampleReport model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        model.Id = _reports.Max(r => r.Id) + 1;
        model.CreatedBy = user?.FullName ?? "Unknown";
        model.CreatedAt = DateTime.UtcNow;
        model.Status = "Draft";
        _reports.Add(model);

        _logger.LogInformation("Report created by {User}: {Name}", user?.Email, model.Name);
        TempData["SuccessMessage"] = "Report created successfully";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Delete report - requires Report.Admin
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanAdminReports")]
    public async Task<IActionResult> Delete(int id)
    {
        var report = _reports.FirstOrDefault(r => r.Id == id);
        if (report == null)
            return NotFound();

        _reports.Remove(report);

        var user = await _userManager.GetUserAsync(User);
        _logger.LogInformation("Report deleted by {User}: {Name}", user?.Email, report.Name);
        TempData["SuccessMessage"] = "Report deleted successfully";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Report administration
    /// </summary>
    [Authorize(Policy = "CanAdminReports")]
    public IActionResult Settings()
    {
        return View();
    }
}

/// <summary>
/// Sample report model for demonstration
/// </summary>
public class SampleReport
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string CreatedBy { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Draft";
}
