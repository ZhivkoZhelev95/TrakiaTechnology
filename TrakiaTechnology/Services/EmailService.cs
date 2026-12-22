using System.Net.Http.Headers;
using System.Net.Http.Json;
using TrakiaTechnology.Models;

namespace TrakiaTechnology.Services
{
    public class EmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendContactEmailAsync(
            ContactViewModel model)
        {
            try
            {
                var apiKey = _configuration["Resend:ApiKey"];

                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    _logger.LogError("Resend API key is missing.");
                    return false;
                }

                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api.resend.com/emails");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                request.Content = JsonContent.Create(new
                {
                    from = "Trakia Technology <contact@trakiatechnology2026.com>",
                    to = new[] { "ganev02@gmail.com" },
                    reply_to = model.Email,
                    subject = $"Website Enquiry: {model.Subject}",
                    text = $"""
                        New enquiry from Trakia Technology website

                        Name: {model.FullName}
                        Email: {model.Email}
                        Company: {model.Company ?? "Not provided"}
                        Phone: {model.Phone ?? "Not provided"}
                        Subject: {model.Subject}

                        Message:
                        {model.Message}
                        """
                });

                using var response =
                    await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Email delivery request failed: {StatusCode}",
                        response.StatusCode);

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send contact email.");
                return false;
            }
        }
    }
}