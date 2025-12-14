using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LoginSystem.Models;

namespace LoginSystem.Controllers;

/// <summary>
/// Controller for document management - demonstrates resource-specific role access
/// </summary>
[Authorize]
public class DocumentsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<DocumentsController> _logger;

    // Sample documents for demonstration
    private static readonly List<SampleDocument> _documents = new()
    {
        new SampleDocument { Id = 1, Title = "Company Policy", Content = "Official company policies and guidelines...", Author = "Admin", CreatedAt = DateTime.UtcNow.AddDays(-30), IsConfidential = false },
        new SampleDocument { Id = 2, Title = "Financial Report Q3", Content = "Quarterly financial report with revenue analysis...", Author = "Finance Team", CreatedAt = DateTime.UtcNow.AddDays(-15), IsConfidential = true },
        new SampleDocument { Id = 3, Title = "Project Roadmap", Content = "Development roadmap for 2025...", Author = "Product Team", CreatedAt = DateTime.UtcNow.AddDays(-7), IsConfidential = false },
        new SampleDocument { Id = 4, Title = "Employee Handbook", Content = "Complete guide for new employees...", Author = "HR", CreatedAt = DateTime.UtcNow.AddDays(-60), IsConfidential = false },
        new SampleDocument { Id = 5, Title = "Security Audit Results", Content = "Results from the latest security audit...", Author = "Security Team", CreatedAt = DateTime.UtcNow.AddDays(-3), IsConfidential = true }
    };

    public DocumentsController(UserManager<ApplicationUser> userManager, ILogger<DocumentsController> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    /// <summary>
    /// View documents - requires Document.Reader or higher
    /// </summary>
    [Authorize(Policy = "CanReadDocuments")]
    public IActionResult Index()
    {
        var canWrite = User.IsInRole(RoleDefinitions.Documents.Writer) || 
                       User.IsInRole(RoleDefinitions.Documents.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);
        var canAdmin = User.IsInRole(RoleDefinitions.Documents.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);

        ViewBag.CanWrite = canWrite;
        ViewBag.CanAdmin = canAdmin;
        
        return View(_documents);
    }

    /// <summary>
    /// View a specific document
    /// </summary>
    [Authorize(Policy = "CanReadDocuments")]
    public IActionResult View(int id)
    {
        var document = _documents.FirstOrDefault(d => d.Id == id);
        if (document == null)
            return NotFound();

        var canWrite = User.IsInRole(RoleDefinitions.Documents.Writer) || 
                       User.IsInRole(RoleDefinitions.Documents.Admin) ||
                       User.IsInRole(RoleDefinitions.Organizational.SuperAdmin);
        ViewBag.CanWrite = canWrite;

        return View(document);
    }

    /// <summary>
    /// Create new document - requires Document.Writer or higher
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CanWriteDocuments")]
    public IActionResult Create()
    {
        return View(new SampleDocument());
    }

    /// <summary>
    /// Create new document (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanWriteDocuments")]
    public async Task<IActionResult> Create(SampleDocument model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.GetUserAsync(User);
        model.Id = _documents.Max(d => d.Id) + 1;
        model.Author = user?.FullName ?? "Unknown";
        model.CreatedAt = DateTime.UtcNow;
        _documents.Add(model);

        _logger.LogInformation("Document created by {User}: {Title}", user?.Email, model.Title);
        TempData["SuccessMessage"] = "Document created successfully";
        
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Edit document - requires Document.Writer or higher
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CanWriteDocuments")]
    public IActionResult Edit(int id)
    {
        var document = _documents.FirstOrDefault(d => d.Id == id);
        if (document == null)
            return NotFound();

        return View(document);
    }

    /// <summary>
    /// Edit document (POST)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanWriteDocuments")]
    public async Task<IActionResult> Edit(SampleDocument model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var document = _documents.FirstOrDefault(d => d.Id == model.Id);
        if (document == null)
            return NotFound();

        document.Title = model.Title;
        document.Content = model.Content;
        document.IsConfidential = model.IsConfidential;

        var user = await _userManager.GetUserAsync(User);
        _logger.LogInformation("Document edited by {User}: {Title}", user?.Email, model.Title);
        TempData["SuccessMessage"] = "Document updated successfully";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Delete document - requires Document.Admin
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanAdminDocuments")]
    public async Task<IActionResult> Delete(int id)
    {
        var document = _documents.FirstOrDefault(d => d.Id == id);
        if (document == null)
            return NotFound();

        _documents.Remove(document);

        var user = await _userManager.GetUserAsync(User);
        _logger.LogInformation("Document deleted by {User}: {Title}", user?.Email, document.Title);
        TempData["SuccessMessage"] = "Document deleted successfully";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Document admin settings
    /// </summary>
    [Authorize(Policy = "CanAdminDocuments")]
    public IActionResult Settings()
    {
        return View();
    }
}

/// <summary>
/// Sample document model for demonstration
/// </summary>
public class SampleDocument
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Author { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsConfidential { get; set; }
}
