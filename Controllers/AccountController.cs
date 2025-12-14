using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LoginSystem.Services;
using LoginSystem.Models.ViewModels;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        UserManager<ApplicationUser> userManager, 
        SignInManager<ApplicationUser> signInManager,
        IEmailService emailService,
        ILogger<AccountController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _logger = logger;
    }

    #region Registration with Two-Factor

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Check if user already exists
        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
        {
            if (existingUser.IsEmailVerified)
            {
                ModelState.AddModelError("", "A user with this email address already exists.");
                return View(model);
            }
            else
            {
                // User exists but not verified, delete and allow re-registration
                await _userManager.DeleteAsync(existingUser);
            }
        }

        // Generate verification code
        var verificationCode = GenerateVerificationCode();

        var user = new ApplicationUser 
        { 
            UserName = model.Email, 
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            IsEmailVerified = false,
            RegistrationVerificationCode = verificationCode,
            RegistrationCodeExpiry = DateTime.UtcNow.AddMinutes(10)
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            // Send verification email
            await _emailService.SendVerificationCodeAsync(model.Email, verificationCode, "Registration");
            
            // Store email in TempData for verification page
            TempData["RegistrationEmail"] = model.Email;
            
            _logger.LogInformation("User {Email} registered, verification code sent", model.Email);
            
            return RedirectToAction(nameof(VerifyRegistration));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult VerifyRegistration()
    {
        var email = TempData["RegistrationEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Register));

        TempData.Keep("RegistrationEmail");
        
        return View(new VerifyCodeViewModel { Email = email, Purpose = "Registration" });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyRegistration(VerifyCodeViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email ?? "");
        if (user == null)
        {
            ModelState.AddModelError("", "User not found.");
            return View(model);
        }

        // Check if code is valid and not expired
        if (user.RegistrationVerificationCode != model.Code)
        {
            ModelState.AddModelError("", "Invalid verification code.");
            return View(model);
        }

        if (user.RegistrationCodeExpiry < DateTime.UtcNow)
        {
            ModelState.AddModelError("", "The verification code has expired. Please register again.");
            await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Register));
        }

        // Mark email as verified
        user.IsEmailVerified = true;
        user.RegistrationVerificationCode = null;
        user.RegistrationCodeExpiry = null;
        await _userManager.UpdateAsync(user);

        // Sign in the user
        await _signInManager.SignInAsync(user, isPersistent: false);
        
        _logger.LogInformation("User {Email} verified and signed in", model.Email);
        
        TempData["SuccessMessage"] = "Registration successful! Welcome!";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendRegistrationCode()
    {
        var email = TempData["RegistrationEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Register));

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || user.IsEmailVerified)
            return RedirectToAction(nameof(Register));

        // Generate new code
        var newCode = GenerateVerificationCode();
        user.RegistrationVerificationCode = newCode;
        user.RegistrationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        // Send new code
        await _emailService.SendVerificationCodeAsync(email, newCode, "Registration");
        
        TempData["RegistrationEmail"] = email;
        TempData["InfoMessage"] = "A new verification code has been sent to your email address.";
        
        return RedirectToAction(nameof(VerifyRegistration));
    }

    #endregion

    #region Login with Two-Factor

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid login credentials.");
            return View(model);
        }

        // Check if email is verified
        if (!user.IsEmailVerified)
        {
            ModelState.AddModelError("", "Email address is not verified. Please register again.");
            return View(model);
        }

        // Verify password without signing in
        var passwordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!passwordValid)
        {
            ModelState.AddModelError("", "Invalid login credentials.");
            return View(model);
        }

        // Generate 2FA code
        var twoFactorCode = GenerateVerificationCode();
        user.TwoFactorCode = twoFactorCode;
        user.TwoFactorCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        // Send 2FA code via email
        await _emailService.SendVerificationCodeAsync(model.Email, twoFactorCode, "Login");

        // Store login info in TempData
        TempData["LoginEmail"] = model.Email;
        TempData["RememberMe"] = model.RememberMe.ToString();
        TempData["ReturnUrl"] = returnUrl;

        _logger.LogInformation("2FA code sent to {Email} for login", model.Email);

        return RedirectToAction(nameof(VerifyLogin));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult VerifyLogin()
    {
        var email = TempData["LoginEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Login));

        TempData.Keep("LoginEmail");
        TempData.Keep("RememberMe");
        TempData.Keep("ReturnUrl");

        return View(new VerifyCodeViewModel { Email = email, Purpose = "Login" });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyLogin(VerifyCodeViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email ?? "");
        if (user == null)
        {
            ModelState.AddModelError("", "User not found.");
            return View(model);
        }

        // Verify the 2FA code
        if (user.TwoFactorCode != model.Code)
        {
            ModelState.AddModelError("", "Invalid verification code.");
            return View(model);
        }

        if (user.TwoFactorCodeExpiry < DateTime.UtcNow)
        {
            ModelState.AddModelError("", "The verification code has expired. Please try again.");
            return RedirectToAction(nameof(Login));
        }

        // Clear the 2FA code
        user.TwoFactorCode = null;
        user.TwoFactorCodeExpiry = null;
        await _userManager.UpdateAsync(user);

        // Get remember me preference
        var rememberMe = TempData["RememberMe"]?.ToString() == "True";
        var returnUrl = TempData["ReturnUrl"]?.ToString();

        // Sign in the user
        await _signInManager.SignInAsync(user, isPersistent: rememberMe);

        _logger.LogInformation("User {Email} successfully logged in with 2FA", model.Email);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendLoginCode()
    {
        var email = TempData["LoginEmail"]?.ToString();
        if (string.IsNullOrEmpty(email))
            return RedirectToAction(nameof(Login));

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return RedirectToAction(nameof(Login));

        // Generate new code
        var newCode = GenerateVerificationCode();
        user.TwoFactorCode = newCode;
        user.TwoFactorCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(user);

        // Send new code
        await _emailService.SendVerificationCodeAsync(email, newCode, "Login");

        TempData["LoginEmail"] = email;
        TempData.Keep("RememberMe");
        TempData.Keep("ReturnUrl");
        TempData["InfoMessage"] = "A new verification code has been sent to your email address.";

        return RedirectToAction(nameof(VerifyLogin));
    }

    #endregion

    #region Logout

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var email = User.Identity?.Name;
        await _signInManager.SignOutAsync();
        _logger.LogInformation("User {Email} logged out", email);
        return RedirectToAction("Index", "Home");
    }

    #endregion

    #region Access Denied

    [AllowAnonymous]
    public IActionResult AccessDenied(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    #endregion

    #region Helpers

    private static string GenerateVerificationCode()
    {
        // Generate a 6-digit random code
        var random = new Random();
        return random.Next(100000, 999999).ToString();
    }

    #endregion
}
