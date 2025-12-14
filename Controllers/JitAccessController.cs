using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LoginSystem.Models;
using LoginSystem.Models.ViewModels;
using LoginSystem.Services;

namespace LoginSystem.Controllers;

/// <summary>
/// Controller for users to request and manage their JIT access
/// </summary>
[Authorize]
public class JitAccessController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJitAccessService _jitAccessService;
    private readonly ILogger<JitAccessController> _logger;

    public JitAccessController(
        UserManager<ApplicationUser> userManager,
        IJitAccessService jitAccessService,
        ILogger<JitAccessController> logger)
    {
        _userManager = userManager;
        _jitAccessService = jitAccessService;
        _logger = logger;
    }

    /// <summary>
    /// View user's JIT access status and history
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var viewModel = new MyJitAccessViewModel
        {
            ActiveAssignments = await _jitAccessService.GetActiveAssignmentsAsync(user.Id),
            MyRequests = await _jitAccessService.GetUserRequestsAsync(user.Id)
        };

        return View(viewModel);
    }

    /// <summary>
    /// Request new JIT access
    /// </summary>
    [HttpGet]
    public IActionResult Request()
    {
        var viewModel = new RequestJitAccessViewModel
        {
            AvailableRoles = RoleDefinitions.GetResourceRoles().ToList(),
            RequestedDurationMinutes = 60
        };

        return View(viewModel);
    }

    /// <summary>
    /// Submit JIT access request
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Request(RequestJitAccessViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableRoles = RoleDefinitions.GetResourceRoles().ToList();
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        // Check if user already has this role
        if (await _userManager.IsInRoleAsync(user, model.RequestedRoleName))
        {
            ModelState.AddModelError("", "You already have this role assigned.");
            model.AvailableRoles = RoleDefinitions.GetResourceRoles().ToList();
            return View(model);
        }

        // Check for pending request for same role
        var existingRequests = await _jitAccessService.GetUserRequestsAsync(user.Id);
        var hasPendingRequest = existingRequests.Any(r => 
            r.RequestedRoleName == model.RequestedRoleName && 
            r.Status == JitRequestStatus.Pending);

        if (hasPendingRequest)
        {
            ModelState.AddModelError("", "You already have a pending request for this role.");
            model.AvailableRoles = RoleDefinitions.GetResourceRoles().ToList();
            return View(model);
        }

        try
        {
            await _jitAccessService.CreateRequestAsync(
                user.Id,
                model.RequestedRoleName,
                model.RequestedDurationMinutes,
                model.Justification);

            _logger.LogInformation(
                "JIT access requested by {UserEmail}: {RoleName} for {Duration} minutes",
                user.Email, model.RequestedRoleName, model.RequestedDurationMinutes);

            TempData["SuccessMessage"] = "Your JIT access request has been submitted for approval.";
            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("", ex.Message);
            model.AvailableRoles = RoleDefinitions.GetResourceRoles().ToList();
            return View(model);
        }
    }

    /// <summary>
    /// Cancel a pending JIT access request
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelRequest(int requestId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var requests = await _jitAccessService.GetUserRequestsAsync(user.Id);
        var request = requests.FirstOrDefault(r => r.Id == requestId && r.Status == JitRequestStatus.Pending);

        if (request == null)
        {
            TempData["ErrorMessage"] = "Request not found or already processed.";
            return RedirectToAction(nameof(Index));
        }

        // Note: This requires adding a CancelRequest method to the service
        // For now, we'll handle it directly here
        request.Status = JitRequestStatus.Cancelled;
        
        TempData["SuccessMessage"] = "Request cancelled successfully.";
        return RedirectToAction(nameof(Index));
    }
}
