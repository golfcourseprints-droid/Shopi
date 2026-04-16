using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using Shopi.Identity.Domain.Interfaces;

namespace Shopi.Identity.Infrastructure.Strategies.Email;

public class SendGridStrategy : IEmailStrategy
{
    private readonly SendGridClient _client;
    private readonly string _frontendBaseUrl;

    public SendGridStrategy(IConfiguration configuration)
    {
        var apiKey = configuration.GetValue<string>("SendGridApiKey");
        _client = new SendGridClient(apiKey);

        _frontendBaseUrl = configuration["FrontendBaseUrl"]
            ?? throw new InvalidOperationException(
                "FrontendBaseUrl is not configured. Set it in appsettings or as an environment variable.");
    }

    public async Task SendMessageAsync(string to, string body)
    {
        var baseUrl = _frontendBaseUrl.TrimEnd('/');
        var from = new EmailAddress("viphaelnev@gmail.com");
        var destination = new EmailAddress(to);
        var msg = MailHelper.CreateSingleTemplateEmail(from, destination,
            "d-2d2b031c90ee40fd8209968d10dfdbe7", new { button_url = $"{baseUrl}/confirm-email?token={body}" });
        await _client.SendEmailAsync(msg).ConfigureAwait(false);
    }
}