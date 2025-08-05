using zeynerp.Application.Common.Models;

namespace zeynerp.Application.Common.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subject, string body);
        Task<bool> SendEmailConfirmationAsync(string to, string userName, string confirmationLink);
        Task<bool> SendPasswordResetAsync(string email, string resetLink);
        Task<bool> SendWelcomeEmailAsync(string email, string userName);
    }
}