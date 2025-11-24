using Microsoft.AspNetCore.Identity;

public class ApplicationUser : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    
    // Two-Factor Authentication Fields
    public string? TwoFactorCode { get; set; }
    public DateTime? TwoFactorCodeExpiry { get; set; }
    public bool IsEmailVerified { get; set; } = false;
    
    // Registration verification
    public string? RegistrationVerificationCode { get; set; }
    public DateTime? RegistrationCodeExpiry { get; set; }
}
