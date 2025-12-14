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
    
    // Role-related properties
    /// <summary>
    /// The organizational role assigned to this user (hierarchical)
    /// </summary>
    public string? OrganizationalRole { get; set; }
    
    /// <summary>
    /// Department or team the user belongs to
    /// </summary>
    public string? Department { get; set; }
    
    /// <summary>
    /// When the user was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Full name helper property
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
}
