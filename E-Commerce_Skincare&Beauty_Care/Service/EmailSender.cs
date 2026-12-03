using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using System.Threading.Tasks;
using E_Commerce_Skincare_Beauty_Care.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Skincare_Beauty_Care.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ApplicationDbContext _context;
        public EmailSender(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var settings = await _context.SiteSettings.FirstOrDefaultAsync();

            string senderEmail = settings?.SupportEmail ?? "default@gmail.com";
            string siteName = settings?.SiteName ?? " متجر للمنتجات الطبيعية";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(siteName, senderEmail));
            message.To.Add(new MailboxAddress("", email));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync("smtp.gmail.com", 465, SecureSocketOptions.SslOnConnect);
                string appPassword = "bbhakcqiqwfogvbi";
                await client.AuthenticateAsync(senderEmail, appPassword);
                await client.SendAsync(message);
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
