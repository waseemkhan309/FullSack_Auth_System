using Backend_Auth_System.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Backend_Auth_System.Services.fd_EmailService
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> setting) { 
            _emailSettings = setting.Value;
        }
        
        // Core - send email method
        public async Task fun_SendEmailAsync(string toEmail,string toName, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;

            message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();


            using var client = new SmtpClient();
            await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_emailSettings.Username, _emailSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);


        }


        // sEnd wecome email to user after successful registration and email verification
        public async Task fun_SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "Welcome! Your account is ready.";
            var body = $@"
            <h2>Welcome, {userName}! 🎉</h2>
            <p>Your account has been successfully created and verified.</p>
            <p>You can now log in and start using the app.</p>
            <br/>
            <p>If you have any questions, feel free to reach out.</p>";

            await fun_SendEmailAsync(toEmail, userName, subject, body);


        }

    }
}
