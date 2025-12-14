using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LoginSystem.Models;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    /// <summary>
    /// Just-in-Time role assignments for temporary elevated access
    /// </summary>
    public DbSet<JitRoleAssignment> JitRoleAssignments { get; set; } = null!;
    
    /// <summary>
    /// Pending JIT access requests awaiting approval
    /// </summary>
    public DbSet<JitAccessRequest> JitAccessRequests { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // Configure JitRoleAssignment
        builder.Entity<JitRoleAssignment>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.RoleName);
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => new { e.UserId, e.RoleName, e.IsActive });
            
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.RevokedBy)
                .WithMany()
                .HasForeignKey(e => e.RevokedById)
                .OnDelete(DeleteBehavior.SetNull);
        });
        
        // Configure JitAccessRequest
        builder.Entity<JitAccessRequest>(entity =>
        {
            entity.HasIndex(e => e.RequesterId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.RequestedAt);
            
            entity.HasOne(e => e.Requester)
                .WithMany()
                .HasForeignKey(e => e.RequesterId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.ReviewedBy)
                .WithMany()
                .HasForeignKey(e => e.ReviewedById)
                .OnDelete(DeleteBehavior.SetNull);
                
            entity.HasOne(e => e.JitAssignment)
                .WithMany()
                .HasForeignKey(e => e.JitAssignmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
