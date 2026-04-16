using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using Shopi.Identity.Domain.Interfaces;

namespace Shopi.Identity.Infrastructure.Strategies.Email;

public class SendGridStrategy : IEmailStrategy
{
    private readonly SendGridClient _client;
    private readonly string _senderEmail;
    private readonly string _templateId;
    private readonly string _frontendBaseUrl;

    public SendGridStrategy(IConfiguration configuration)
    {
        var apiKey = configuration.GetValue<string>("SendGridApiKey");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException(
                "SendGridApiKey is not configured. Set it via environment variable SendGridApiKey.");

        _senderEmail = configuration.GetValue<string>("SendGridSenderEmail")
                       ?? throw new InvalidOperationException(
                           "SendGridSenderEmail is not configured. Set it via environment variable SendGridSenderEmail.");

        _templateId = configuration.GetValue<string>("SendGridTemplateId")
                      ?? throw new InvalidOperationException(
                          "SendGridTemplateId is not configured. Set it via environment variable SendGridTemplateId.");

        _frontendBaseUrl = configuration.GetValue<string>("FrontendBaseUrl")
                           ?? throw new InvalidOperationException(
                               "FrontendBaseUrl is not configured. Set it via environment variable FrontendBaseUrl.");

        _client = new SendGridClient(apiKey);
    }

    public async Task SendMessageAsync(string to, string body)
    {
        var from = new EmailAddress(_senderEmail);
        var destination = new EmailAddress(to);
        var confirmUrl = $"{_frontendBaseUrl.TrimEnd('/')}/confirm-email?token={body}";
        var msg = MailHelper.CreateSingleTemplateEmail(from, destination,
            _templateId, new { button_url = confirmUrl });
        await _client.SendEmailAsync(msg).ConfigureAwait(false);
    }
}
