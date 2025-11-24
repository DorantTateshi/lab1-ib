namespace LoginSystem.Services;

/// <summary>
/// Development email service that logs verification codes to console
/// Use this for testing without configuring actual email
/// </summary>
public class DevelopmentEmailService : IEmailService
{
    private readonly ILogger<DevelopmentEmailService> _logger;

    public DevelopmentEmailService(ILogger<DevelopmentEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendVerificationCodeAsync(string email, string code, string purpose)
    {
        _logger.LogInformation("======================================");
        _logger.LogInformation("📧 EMAIL SIMULATION");
        _logger.LogInformation("To: {Email}", email);
        _logger.LogInformation("Purpose: {Purpose}", purpose);
        _logger.LogInformation("🔑 VERIFICATION CODE: {Code}", code);
        _logger.LogInformation("======================================");
        
        return Task.CompletedTask;
    }
}

