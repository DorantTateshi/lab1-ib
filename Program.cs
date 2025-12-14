using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LoginSystem.Services;
using LoginSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Database configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity configuration with secure password requirements
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password requirements
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    
    // User settings
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure application cookie for secure session management
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    
    // Session expiration settings
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Session expires after 60 minutes
    options.SlidingExpiration = true; // Reset expiration on activity
    
    // Cookie security settings
    options.Cookie.Name = "LoginSystem.Auth";
    options.Cookie.HttpOnly = true; // Prevent JavaScript access
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // HTTPS in production
    options.Cookie.SameSite = SameSiteMode.Strict; // CSRF protection
    options.Cookie.IsEssential = true;
});

// Configure session for TempData
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// Email service configuration
// Configure email settings from appsettings
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

if (builder.Environment.IsDevelopment())
{
    // Use Mailpit in development (SMTP on localhost:1025, Web UI on localhost:8025)
    // Falls back to console logging if Mailpit is not running
    builder.Services.AddScoped<IEmailService, MailpitEmailService>();
}
else
{
    // Use real email service in production
    builder.Services.AddScoped<IEmailService, EmailService>();
}

// JIT Access Service
builder.Services.AddScoped<IJitAccessService, JitAccessService>();

// Background service for cleaning up expired JIT assignments
builder.Services.AddHostedService<JitCleanupService>();

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure anti-forgery for CSRF protection
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// ============================================
// Authorization Policies Configuration
// ============================================
builder.Services.AddAuthorization(options =>
{
    // Organizational Role Policies (Hierarchical)
    // SuperAdmin has access to everything
    options.AddPolicy("RequireSuperAdmin", policy =>
        policy.RequireRole(RoleDefinitions.Organizational.SuperAdmin));
    
    // Admin policy - SuperAdmin and Admin
    options.AddPolicy("RequireAdmin", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Organizational.Admin));
    
    // Manager policy - SuperAdmin, Admin, and Manager
    options.AddPolicy("RequireManager", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Organizational.Admin,
            RoleDefinitions.Organizational.Manager));
    
    // Employee policy - All except basic User
    options.AddPolicy("RequireEmployee", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Organizational.Admin,
            RoleDefinitions.Organizational.Manager,
            RoleDefinitions.Organizational.Employee));
    
    // ============================================
    // Resource-Specific Policies (Least Privilege)
    // ============================================
    
    // Document policies
    options.AddPolicy("CanReadDocuments", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Documents.Reader,
            RoleDefinitions.Documents.Writer,
            RoleDefinitions.Documents.Admin));
    
    options.AddPolicy("CanWriteDocuments", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Documents.Writer,
            RoleDefinitions.Documents.Admin));
    
    options.AddPolicy("CanAdminDocuments", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Documents.Admin));
    
    // Report policies
    options.AddPolicy("CanViewReports", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Reports.Viewer,
            RoleDefinitions.Reports.Creator,
            RoleDefinitions.Reports.Admin));
    
    options.AddPolicy("CanCreateReports", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Reports.Creator,
            RoleDefinitions.Reports.Admin));
    
    options.AddPolicy("CanAdminReports", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Reports.Admin));
    
    // Database policies
    options.AddPolicy("CanReadDatabase", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Database.Reader,
            RoleDefinitions.Database.Writer,
            RoleDefinitions.Database.Admin));
    
    options.AddPolicy("CanWriteDatabase", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Database.Writer,
            RoleDefinitions.Database.Admin));
    
    options.AddPolicy("CanAdminDatabase", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Database.Admin));
    
    // Settings policies
    options.AddPolicy("CanViewSettings", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Organizational.Admin,
            RoleDefinitions.Settings.Viewer,
            RoleDefinitions.Settings.Editor));
    
    options.AddPolicy("CanEditSettings", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Settings.Editor));
    
    // Audit policies
    options.AddPolicy("CanViewAudit", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Audit.Viewer,
            RoleDefinitions.Audit.Admin));
    
    options.AddPolicy("CanAdminAudit", policy =>
        policy.RequireRole(
            RoleDefinitions.Organizational.SuperAdmin,
            RoleDefinitions.Audit.Admin));
});

var app = builder.Build();

// Seed roles and default admin on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Ensure database is created and migrated
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
        
        // Seed roles
        await RoleSeeder.SeedRolesAsync(app.Services);
        
        // Seed default admin (only in development or if no users exist)
        if (app.Environment.IsDevelopment())
        {
            await RoleSeeder.SeedDefaultAdminAsync(app.Services);
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // HTTP Strict Transport Security
}

app.UseHttpsRedirection();
app.UseRouting();

// Security middleware
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
