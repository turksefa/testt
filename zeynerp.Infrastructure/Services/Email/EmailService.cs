using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using zeynerp.Application.Common.Interfaces;
using zeynerp.Application.Common.Models;
using zeynerp.Infrastructure.Configuration;

namespace zeynerp.Infrastructure.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromEmail));
                message.To.Add(new MailboxAddress("", to));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.Port, SecureSocketOptions.StartTls);
                    client.AuthenticationMechanisms.Remove("XOAUTH2");
                    await client.AuthenticateAsync(_emailSettings.FromEmail, _emailSettings.Password);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SendEmailConfirmationAsync(string to, string userName, string confirmationLink)
        {
            var subject = "Hesap Onaylama";
            var body = $@"
            <html>
            <body>
                <h2>Merhaba {userName},</h2>
                <p>Hesabınızı onaylamak için aşağıdaki bağlantıya tıklayın:</p>
                <a href='{confirmationLink}' style='background-color: #4CAF50; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Hesabı Onayla</a>
                <p>Eğer bu işlemi siz yapmadıysanız, bu e-postayı görmezden gelebilirsiniz.</p>
                <br>
                <p>Teşekkürler,<br>Uygulama Ekibi</p>
            </body>
            </html>";

            return await SendEmailAsync(to, subject, body);
        }

        public Task<bool> SendPasswordResetAsync(string email, string resetLink)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendWelcomeEmailAsync(string email, string userName)
        {
            throw new NotImplementedException();
        }
    }
}