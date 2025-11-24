using AuthReference.BLL.Config;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthReference.BLL.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly IConfiguration _configuration;

        public EmailService(IOptions<EmailSettings> emailSettings, IConfiguration configuration)
        {
            _emailSettings = emailSettings.Value;
            _configuration = configuration;
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string token)
        {
            // Get the base URL for the reset link from appsettings
            string resetUrlBase = _configuration["FrontEndSettings:ResetPasswordUrl"]!;
            string resetLink = $"{resetUrlBase}?token={token}";

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "Your Password Reset Link";

            // Create a simple text body
            var builder = new BodyBuilder();
            builder.HtmlBody = $"""
                <p>Hello,</p>
                <p>Please click the link below to reset your password:</p>
                <p><a href="{resetLink}">{resetLink}</a></p>
                <p>If you did not request this, please ignore this email.</p>
                """;
            email.Body = builder.ToMessageBody();

            // Connect to the SMTP server and send
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.SmtpPass);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }
}
