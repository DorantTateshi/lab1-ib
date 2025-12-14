using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoginSystem.Models;

/// <summary>
/// Represents a request for Just-in-Time access to a role.
/// Users can request temporary elevated privileges which need admin approval.
/// </summary>
public class JitAccessRequest
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string RequesterId { get; set; } = null!;
    
    [ForeignKey(nameof(RequesterId))]
    public ApplicationUser Requester { get; set; } = null!;
    
    [Required]
    [StringLength(256)]
    public string RequestedRoleName { get; set; } = null!;
    
    /// <summary>
    /// Requested duration in minutes
    /// </summary>
    [Required]
    [Range(15, 480)] // 15 minutes to 8 hours max
    public int RequestedDurationMinutes { get; set; }
    
    /// <summary>
    /// Business justification for the access request
    /// </summary>
    [Required]
    [StringLength(1000)]
    public string Justification { get; set; } = null!;
    
    /// <summary>
    /// When the request was submitted
    /// </summary>
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Current status of the request
    /// </summary>
    public JitRequestStatus Status { get; set; } = JitRequestStatus.Pending;
    
    /// <summary>
    /// Who reviewed this request (null if still pending)
    /// </summary>
    public string? ReviewedById { get; set; }
    
    [ForeignKey(nameof(ReviewedById))]
    public ApplicationUser? ReviewedBy { get; set; }
    
    /// <summary>
    /// When the request was reviewed
    /// </summary>
    public DateTime? ReviewedAt { get; set; }
    
    /// <summary>
    /// Admin notes when approving/denying
    /// </summary>
    [StringLength(500)]
    public string? ReviewNotes { get; set; }
    
    /// <summary>
    /// The resulting JIT assignment if approved
    /// </summary>
    public int? JitAssignmentId { get; set; }
    
    [ForeignKey(nameof(JitAssignmentId))]
    public JitRoleAssignment? JitAssignment { get; set; }
}

public enum JitRequestStatus
{
    Pending = 0,
    Approved = 1,
    Denied = 2,
    Expired = 3, // Request expired before review
    Cancelled = 4 // Cancelled by requester
}
