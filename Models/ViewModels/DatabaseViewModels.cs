using System;

namespace LoginSystem.Models.ViewModels
{
    public class DatabaseStatsViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalRoles { get; set; }
        public int ActiveJitAssignments { get; set; }
        public int TotalJitAssignments { get; set; }
    }

    public class UserRowViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }
        public string? OrganizationalRole { get; set; }
        public string? Department { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

