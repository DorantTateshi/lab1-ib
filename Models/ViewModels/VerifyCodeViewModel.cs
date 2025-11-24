using System.ComponentModel.DataAnnotations;

namespace LoginSystem.Models.ViewModels;

public class VerifyCodeViewModel
{
    [Required(ErrorMessage = "Verification code is required")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "The code must be 6 digits")]
    [Display(Name = "Verification Code")]
    public string Code { get; set; } = string.Empty;

    public string? Email { get; set; }
    
    public string? Purpose { get; set; }
    
    public bool RememberMe { get; set; }
}

