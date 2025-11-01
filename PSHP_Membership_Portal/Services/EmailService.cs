using System.Net;
using System.Net.Mail;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using MimeKit;

namespace PSHP_Membership_Portal.Services
{


    public class EmailSettings
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string SmtpUsername { get; set; }
        public string SmtpPassword { get; set; }
        public string FromName { get; set; }
        public string FromAddress { get; set; }
        public bool EnableSsl { get; set; }
    }

    public interface IEmailService
    {
        Task SendLoginCredentialsAsync(string email, string name, string userId, string tempPassword, HttpContext httpContext);
        Task SendMailAsync(string Email, string emailSubject, string emailBody);
        Task SendPasswordChangeEmailAsync(string Email, string emailSubject, string emailBody);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }



        public async Task SendLoginCredentialsAsync(string email, string name, string userId, string tempPassword, HttpContext httpContext)
        {
            try
            {
                var loginUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/Account/Login";

                // Create MimeMessage (MailKit)
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
                message.To.Add(new MailboxAddress(name, email));
                message.Subject = "Your PSHP Membership Account Credentials";

                // Add headers to improve inbox placement
                message.Headers.Add("Precedence", "bulk");  // For transactional emails
                message.Headers.Add("X-Mailer", "PSHP-MailKit");
                message.Headers.Add("X-Priority", "1");
                message.MessageId = $"<{Guid.NewGuid()}@pshp.com.pk>";
                // HTML body
                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = CreateEmailBody(name, userId, tempPassword, loginUrl)
                };
                message.Body = bodyBuilder.ToMessageBody();

                // Configure & send using MailKit's SmtpClient
                using var client = new MailKit.Net.Smtp.SmtpClient();
                // For port 465 (SSL):
                await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, SecureSocketOptions.SslOnConnect);

                // For port 587 (STARTTLS):
                // await client.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(_settings.SmtpUsername, _settings.SmtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to send email: " + ex.Message);
            }
        }

        public async Task SendMailAsync(string email, string emailSubject, string emailBody)
        {
            try
            {
                // Create MimeMessage
                var mailMessage = new MimeMessage();
                mailMessage.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
                mailMessage.To.Add(new MailboxAddress("", email)); // Empty name if recipient name not available
                mailMessage.Subject = emailSubject;

                // Add deliverability headers
                mailMessage.Headers.Add("Precedence", "bulk");
                mailMessage.Headers.Add("X-Auto-Response-Suppress", "All");
                mailMessage.MessageId = $"<{Guid.NewGuid()}@{_settings.FromAddress.Split('@')[1]}>";

                // Create multipart body (HTML + Plain-text)
                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = emailBody
                };
                mailMessage.Body = bodyBuilder.ToMessageBody();

                // Configure MailKit SMTP client
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();

                // For port 465 (SSL):
                await smtpClient.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort,
                                            SecureSocketOptions.SslOnConnect);

                // OR for port 587 (STARTTLS):
                // await smtpClient.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, 
                //                             SecureSocketOptions.StartTls);

                await smtpClient.AuthenticateAsync(_settings.SmtpUsername, _settings.SmtpPassword);
                await smtpClient.SendAsync(mailMessage);
                await smtpClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log the error (recommended)
                // logger.LogError(ex, "Failed to send email to {Email}", email);
                throw; // Re-throw or handle as needed
            }
        }

        private string CreateEmailBody(string name, string userId, string tempPassword, string loginUrl)
        {
            return $@"
        <!DOCTYPE html>
        <html>
        <head>
            <style>
                body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; }}
                .header {{ color: #0066cc; font-size: 24px; margin-bottom: 20px; }}
                .credentials {{ background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 15px 0; }}
                .button {{ display: inline-block; background: #0066cc; color: white; padding: 10px 15px; text-decoration: none; border-radius: 5px; }}
                .footer {{ font-size: 0.8em; color: #666; margin-top: 20px; }}
            </style>
        </head>
        <body>
            <div class='header'>Welcome to PSHP, {name}!</div>
            
            <p>Your membership account has been created successfully. Below are your login credentials:</p>
            
            <div class='credentials'>
                <p><strong>User ID:</strong> {userId}</p>
                <p><strong>Temporary Password:</strong> {tempPassword}</p>
            </div>
            
            
            <p><strong>Important:</strong> For security reasons, please change your password after first login.</p>
            
            <div class='footer'>
                <p>This is an automated message. Please do not reply to this email.</p>
                <p>&copy; {DateTime.Now.Year} Pakistan Society of Health-System Pharmacists</p>
            </div>
        </body>
        </html>";
        }

        public async Task SendPasswordChangeEmailAsync(string email, string subject, string message)
        {
            try
            {
                // Create MimeMessage (MailKit)
                var mailMessage = new MimeMessage();
                mailMessage.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
                mailMessage.To.Add(new MailboxAddress("", email)); // Empty name if not available
                mailMessage.Subject = subject;

                // Add headers to improve deliverability
                mailMessage.Headers.Add("Precedence", "bulk");
                mailMessage.MessageId = $"<{Guid.NewGuid()}@{_settings.FromAddress.Split('@')[1]}>";

                // HTML + Plain-text alternative
                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = message
                };
                mailMessage.Body = bodyBuilder.ToMessageBody();

                // Configure SMTP client (MailKit)
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();

                // For port 465 (SSL):
                await smtpClient.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort,
                                            SecureSocketOptions.SslOnConnect);

                // OR for port 587 (STARTTLS):
                // await smtpClient.ConnectAsync(_settings.SmtpServer, _settings.SmtpPort, 
                //                             SecureSocketOptions.StartTls);

                await smtpClient.AuthenticateAsync(_settings.SmtpUsername, _settings.SmtpPassword);
                await smtpClient.SendAsync(mailMessage);
                await smtpClient.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log error here
                throw new Exception($"Failed to send email: {ex.Message}");
            }
        }

    }

}
