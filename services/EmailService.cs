using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using CITTADB_MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.services
{
    public interface IEmailService
    {
        // Added optional attachment parameters
        Task SendEmailAsync(string toEmail, string subject, string body, int? creatorId = null, byte[] attachment = null, string attachmentFileName = null);
    }

    public class EmailService : IEmailService
    {
        private readonly DashboardDbContext _context;

        public EmailService(DashboardDbContext context)
        {
            _context = context;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body,
            int? creatorId = null,
            byte[] attachment = null,
            string attachmentFileName = null)
        {
            if (!creatorId.HasValue)
                throw new ArgumentException("Creator ID is required to send email.");

            var creator = await _context.CreatorPasscodes.FirstOrDefaultAsync(c => c.Id == creatorId.Value);
            if (creator == null)
                throw new KeyNotFoundException("Creator not found for the provided ID.");

            using var client = new SmtpClient(creator.SmtpHost, creator.SmtpPort)
            {
                Credentials = new NetworkCredential(creator.SmtpUsername, creator.SmtpPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(creator.SenderEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            // Attach file if provided
            if (attachment != null && !string.IsNullOrEmpty(attachmentFileName))
            {
                var stream = new MemoryStream(attachment);
                mailMessage.Attachments.Add(new Attachment(stream, attachmentFileName));
            }

            await client.SendMailAsync(mailMessage);
        }
    }
}