using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

public interface IEmailSender
{
    Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct);
}

public class FileEmailSender : IEmailSender
{
    private readonly string _outboxDir;
    private readonly ILogger<FileEmailSender> _logger;

    public FileEmailSender(IWebHostEnvironment env, IConfiguration config, ILogger<FileEmailSender> logger)
    {
        _logger = logger;
        var configured = config["Notifications:OutboxDir"];
        _outboxDir = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "..", "..", "outbox")
            : configured;

        if (!Directory.Exists(_outboxDir))
        {
            Directory.CreateDirectory(_outboxDir);
        }
    }

    public async Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct)
    {
        var messageId = $"{Guid.NewGuid():N}";
        var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{messageId}.eml";
        var filePath = Path.Combine(_outboxDir, fileName);

        var boundary = $"----AddisEatsBoundary_{Guid.NewGuid():N}";
        var emlContent =
$@"From: notifications@addiseats.et
To: {message.To}
Subject: {message.Subject}
Date: {DateTime.UtcNow:R}
Message-ID: <{messageId}@addiseats.et>
MIME-Version: 1.0
Content-Type: multipart/alternative; boundary=""{boundary}""

--{boundary}
Content-Type: text/plain; charset=utf-8

{message.TextBody}

--{boundary}
Content-Type: text/html; charset=utf-8

{message.HtmlBody}

--{boundary}--";

        await File.WriteAllTextAsync(filePath, emlContent, ct);
        _logger.LogInformation("Email message {MessageId} written to outbox file {FileName}", messageId, fileName);

        return Result<string>.Ok(messageId);
    }
}
