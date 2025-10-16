using Microsoft.AspNetCore.Identity.UI.Services;

namespace mealmate.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // TODO: Implement actual email sending (using SendGrid, SMTP, etc.)
            // For now, just log it to console for testing
            Console.WriteLine($"=========== EMAIL ===========");
            Console.WriteLine($"To: {email}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {htmlMessage}");
            Console.WriteLine($"=============================");
            
            return Task.CompletedTask;
        }
    }
}
