using System.Net.Http.Json;
using LeaveFlow.Application.Interfaces.Services;
using LeaveFlow.Domain.Common;
using LeaveFlow.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LeaveFlow.Infrastructure.Email;

// Sends transactional email through Brevo's SMTP API.
public sealed partial class BrevoEmailSender : IEmailSender
{
    private readonly HttpClient _httpClient;
    private readonly EmailOptions _options;
    private readonly ILogger<BrevoEmailSender> _logger;

    public BrevoEmailSender(
        HttpClient httpClient,
        IOptions<EmailOptions> options,
        ILogger<BrevoEmailSender> logger
    )
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken = default
    )
    {
        var apiKey = _options.ApiKey.Trim();

        if (string.IsNullOrEmpty(apiKey))
        {
            if (_options.UseConsoleFallback)
            {
                LogEmailNotSent(message.To, message.Subject, message.TextBody);

                return Result.Success();
            }

            return Result.Failure(EmailErrors.NotConfigured);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "v3/smtp/email");
        request.Headers.Add("api-key", apiKey);
        request.Content = JsonContent.Create(
            new
            {
                sender = new { email = _options.SenderEmail, name = _options.SenderName },
                to = new[] { new { email = message.To } },
                subject = message.Subject,
                htmlContent = message.HtmlBody,
                textContent = message.TextBody,
            }
        );

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return Result.Success();
            }

            LogBrevoRejected((int)response.StatusCode);

            return Result.Failure(EmailErrors.DeliveryFailed);
        }
        catch (HttpRequestException exception)
        {
            LogBrevoUnreachable(exception);
            return Result.Failure(EmailErrors.DeliveryFailed);
        }
    }

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Email not sent (no Brevo key). To: {To}. Subject: {Subject}. Body: {Body}"
    )]
    private partial void LogEmailNotSent(string to, string subject, string body);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Brevo rejected the email with status {Status}."
    )]
    private partial void LogBrevoRejected(int status);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not reach Brevo.")]
    private partial void LogBrevoUnreachable(Exception exception);
}
