namespace LoginSystem.Models;

/// <summary>
/// Defines all organizational and resource-specific roles for the application.
/// Follows a hierarchical structure for organizational roles and 
/// least-privilege principle for resource-specific roles.
/// </summary>
public static class RoleDefinitions
{
    #region Organizational Roles (Hierarchy-based)
    
    /// <summary>
    /// Organizational roles follow a hierarchy:
    /// SuperAdmin > Admin > Manager > Employee > User
    /// Higher roles inherit permissions from lower roles.
    /// </summary>
    public static class Organizational
    {
        /// <summary>
        /// Highest level - Full system access, can manage all users and roles
        /// </summary>
        public const string SuperAdmin = "SuperAdmin";
        
        /// <summary>
        /// Organization management - Can manage users, approve JIT requests
        /// </summary>
        public const string Admin = "Admin";
        
        /// <summary>
        /// Team/Department management - Can view team members, limited admin access
        /// </summary>
        public const string Manager = "Manager";
        
        /// <summary>
        /// Standard employee access - Access to employee resources
        /// </summary>
        public const string Employee = "Employee";
        
        /// <summary>
        /// Basic user access - Minimal permissions
        /// </summary>
        public const string User = "User";
        
        /// <summary>
        /// All organizational roles in hierarchical order (highest first)
        /// </summary>
        public static readonly string[] All = { SuperAdmin, Admin, Manager, Employee, User };
        
        /// <summary>
        /// Get the hierarchy level of a role (higher number = more privileges)
        /// </summary>
        public static int GetHierarchyLevel(string roleName) => roleName switch
        {
            SuperAdmin => 5,
            Admin => 4,
            Manager => 3,
            Employee => 2,
            User => 1,
            _ => 0
        };
        
        /// <summary>
        /// Check if roleA is higher in hierarchy than roleB
        /// </summary>
        public static bool IsHigherThan(string roleA, string roleB) 
            => GetHierarchyLevel(roleA) > GetHierarchyLevel(roleB);
    }
    
    #endregion
    
    #region Resource-Specific Roles (Least Privilege)
    
    /// <summary>
    /// Document management roles - precise control over document access
    /// </summary>
    public static class Documents
    {
        public const string Reader = "Document.Reader";
        public const string Writer = "Document.Writer";
        public const string Admin = "Document.Admin";
        
        public static readonly string[] All = { Reader, Writer, Admin };
    }
    
    /// <summary>
    /// Report management roles - access to reports and analytics
    /// </summary>
    public static class Reports
    {
        public const string Viewer = "Report.Viewer";
        public const string Creator = "Report.Creator";
        public const string Admin = "Report.Admin";
        
        public static readonly string[] All = { Viewer, Creator, Admin };
    }
    
    /// <summary>
    /// Database access roles - direct database operations
    /// </summary>
    public static class Database
    {
        public const string Reader = "Database.Reader";
        public const string Writer = "Database.Writer";
        public const string Admin = "Database.Admin";
        
        public static readonly string[] All = { Reader, Writer, Admin };
    }
    
    /// <summary>
    /// System settings roles - configuration access
    /// </summary>
    public static class Settings
    {
        public const string Viewer = "Settings.Viewer";
        public const string Editor = "Settings.Editor";
        
        public static readonly string[] All = { Viewer, Editor };
    }
    
    /// <summary>
    /// Audit and logging roles
    /// </summary>
    public static class Audit
    {
        public const string Viewer = "Audit.Viewer";
        public const string Admin = "Audit.Admin";
        
        public static readonly string[] All = { Viewer, Admin };
    }
    
    #endregion
    
    /// <summary>
    /// Get all defined roles
    /// </summary>
    public static IEnumerable<string> GetAllRoles()
    {
        return Organizational.All
            .Concat(Documents.All)
            .Concat(Reports.All)
            .Concat(Database.All)
            .Concat(Settings.All)
            .Concat(Audit.All);
    }
    
    /// <summary>
    /// Get all resource-specific roles (eligible for JIT access)
    /// </summary>
    public static IEnumerable<string> GetResourceRoles()
    {
        return Documents.All
            .Concat(Reports.All)
            .Concat(Database.All)
            .Concat(Settings.All)
            .Concat(Audit.All);
    }
    
    /// <summary>
    /// Check if a role is a resource-specific role (eligible for JIT)
    /// </summary>
    public static bool IsResourceRole(string roleName)
    {
        return GetResourceRoles().Contains(roleName);
    }
    
    /// <summary>
    /// Check if a role is an organizational role
    /// </summary>
    public static bool IsOrganizationalRole(string roleName)
    {
        return Organizational.All.Contains(roleName);
    }
    
    /// <summary>
    /// Get a friendly display name for a role
    /// </summary>
    public static string GetDisplayName(string roleName)
    {
        return roleName switch
        {
            // Organizational
            Organizational.SuperAdmin => "Super Administrator",
            Organizational.Admin => "Administrator",
            Organizational.Manager => "Manager",
            Organizational.Employee => "Employee",
            Organizational.User => "User",
            
            // Documents
            Documents.Reader => "Document Reader",
            Documents.Writer => "Document Writer",
            Documents.Admin => "Document Administrator",
            
            // Reports
            Reports.Viewer => "Report Viewer",
            Reports.Creator => "Report Creator",
            Reports.Admin => "Report Administrator",
            
            // Database
            Database.Reader => "Database Reader",
            Database.Writer => "Database Writer",
            Database.Admin => "Database Administrator",
            
            // Settings
            Settings.Viewer => "Settings Viewer",
            Settings.Editor => "Settings Editor",
            
            // Audit
            Audit.Viewer => "Audit Viewer",
            Audit.Admin => "Audit Administrator",
            
            _ => roleName
        };
    }
    
    /// <summary>
    /// Get the category of a role
    /// </summary>
    public static string GetCategory(string roleName)
    {
        if (Organizational.All.Contains(roleName)) return "Organizational";
        if (Documents.All.Contains(roleName)) return "Documents";
        if (Reports.All.Contains(roleName)) return "Reports";
        if (Database.All.Contains(roleName)) return "Database";
        if (Settings.All.Contains(roleName)) return "Settings";
        if (Audit.All.Contains(roleName)) return "Audit";
        return "Other";
    }
}
