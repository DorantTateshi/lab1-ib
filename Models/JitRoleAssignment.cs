using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginSystem.Models;

/// <summary>
/// Represents a Just-in-Time (JIT) role assignment with temporary access.
/// JIT access grants privileges only when needed, for a limited time period.
/// </summary>
public class JitRoleAssignment
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = null!;
    
    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
    
    [Required]
    [StringLength(256)]
    public string RoleName { get; set; } = null!;
    
    /// <summary>
    /// When the JIT access was granted
    /// </summary>
    public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// When the JIT access expires (automatically revoked after this time)
    /// </summary>
    [Required]
    public DateTime ExpiresAt { get; set; }
    
    /// <summary>
    /// Reason for requesting this access
    /// </summary>
    [StringLength(500)]
    public string? Reason { get; set; }
    
    /// <summary>
    /// Who approved this JIT access (admin user ID)
    /// </summary>
    public string? ApprovedById { get; set; }
    
    [ForeignKey(nameof(ApprovedById))]
    public ApplicationUser? ApprovedBy { get; set; }
    
    /// <summary>
    /// Whether this assignment is currently active (not revoked or expired)
    /// </summary>
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// If manually revoked, who revoked it
    /// </summary>
    public string? RevokedById { get; set; }
    
    [ForeignKey(nameof(RevokedById))]
    public ApplicationUser? RevokedBy { get; set; }
    
    /// <summary>
    /// When this access was revoked (null if still active or expired naturally)
    /// </summary>
    public DateTime? RevokedAt { get; set; }
    
    /// <summary>
    /// Check if the assignment has expired
    /// </summary>
    [NotMapped]
    public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    
    /// <summary>
    /// Check if the assignment is currently valid (active and not expired)
    /// </summary>
    [NotMapped]
    public bool IsValid => IsActive && !IsExpired;
    
    /// <summary>
    /// Remaining time until expiration
    /// </summary>
    [NotMapped]
    public TimeSpan? TimeRemaining => IsExpired ? null : ExpiresAt - DateTime.UtcNow;
}
