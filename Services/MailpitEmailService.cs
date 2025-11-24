using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace LoginSystem.Services;

/// <summary>
/// Email service for development using Mailpit
/// Mailpit captures all outgoing emails for testing
/// SMTP: localhost:1025 | Web UI: localhost:8025
/// </summary>
public class MailpitEmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<MailpitEmailService> _logger;

    public MailpitEmailService(IOptions<EmailSettings> emailSettings, ILogger<MailpitEmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task SendVerificationCodeAsync(string email, string code, string purpose)
    {
        var subject = purpose switch
        {
            "Registration" => "Registration Confirmation - Verification Code",
            "Login" => "Login - Two-Factor Authentication Verification Code",
            _ => "Verification Code"
        };

        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f4f4; margin: 0; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: #ffffff; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); overflow: hidden; }}
        .header {{ background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; }}
        .content {{ padding: 40px 30px; text-align: center; }}
        .code {{ font-size: 36px; font-weight: bold; letter-spacing: 8px; color: #667eea; background-color: #f8f9fa; padding: 20px 40px; border-radius: 8px; display: inline-block; margin: 20px 0; border: 2px dashed #667eea; }}
        .message {{ color: #666; line-height: 1.6; margin-bottom: 20px; }}
        .warning {{ font-size: 12px; color: #999; margin-top: 20px; }}
        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; color: #999; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔐 {subject}</h1>
        </div>
        <div class='content'>
            <p class='message'>Your verification code is:</p>
            <div class='code'>{code}</div>
            <p class='message'>This code is valid for 10 minutes.</p>
            <p class='warning'>⚠️ If you did not request this code, please ignore this email.</p>
        </div>
        <div class='footer'>
            <p>© 2025 LoginSystem - All rights reserved</p>
        </div>
    </div>
</body>
</html>";

        try
        {
            using var client = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort);
            client.EnableSsl = _emailSettings.UseSsl;
            
            // Mailpit doesn't require authentication
            if (!string.IsNullOrEmpty(_emailSettings.Username))
            {
                client.Credentials = new NetworkCredential(_emailSettings.Username, _emailSettings.Password);
            }

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
            
            _logger.LogInformation("✅ Email sent via Mailpit to {Email}", email);
            _logger.LogInformation("📬 View emails at: http://localhost:8025");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "⚠️ Could not send email via Mailpit. Is Mailpit running?");
            _logger.LogInformation("======================================");
            _logger.LogInformation("📧 EMAIL (Mailpit unavailable)");
            _logger.LogInformation("To: {Email}", email);
            _logger.LogInformation("Purpose: {Purpose}", purpose);
            _logger.LogInformation("🔑 VERIFICATION CODE: {Code}", code);
            _logger.LogInformation("======================================");
            _logger.LogInformation("💡 Start Mailpit with: mailpit");
        }
    }
}

