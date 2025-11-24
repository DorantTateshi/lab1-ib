namespace LoginSystem.Services;

public interface IEmailService
{
    Task SendVerificationCodeAsync(string email, string code, string purpose);
}

