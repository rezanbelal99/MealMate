using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace mealmate.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(IConfiguration configuration, ILogger<EmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var apiKey = _configuration["SendGrid:ApiKey"];
            var fromEmail = _configuration["SendGrid:FromEmail"];
            var fromName = _configuration["SendGrid:FromName"] ?? "MealMate";

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("SendGrid API Key is not configured. Email will not be sent.");
                Console.WriteLine($"=========== EMAIL (NOT SENT - NO API KEY) ===========");
                Console.WriteLine($"To: {email}");
                Console.WriteLine($"Subject: {subject}");
                Console.WriteLine($"Message: {htmlMessage}");
                Console.WriteLine($"====================================================");
                return;
            }

            try
            {
                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(fromEmail, fromName);
                var to = new EmailAddress(email);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, htmlMessage, htmlMessage);

                var response = await client.SendEmailAsync(msg);

                if (response.StatusCode == System.Net.HttpStatusCode.Accepted ||
                    response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    _logger.LogInformation($"Email sent successfully to {email}");
                }
                else
                {
                    var responseBody = await response.Body.ReadAsStringAsync();
                    _logger.LogWarning($"SendGrid returned status code {response.StatusCode}. Response: {responseBody}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending email to {email}");
                Console.WriteLine($"=========== EMAIL ERROR ===========");
                Console.WriteLine($"To: {email}");
                Console.WriteLine($"Subject: {subject}");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"===================================");
            }
        }
    }
}
