using System.Text.RegularExpressions;
using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

public interface ISmsSender
{
    Task<Result<string>> SendAsync(string phoneNumber, string message, CancellationToken ct);
}

public class ConsoleSmsSender : ISmsSender
{
    private readonly ILogger<ConsoleSmsSender> _logger;

    public ConsoleSmsSender(ILogger<ConsoleSmsSender> logger)
    {
        _logger = logger;
    }

    public Task<Result<string>> SendAsync(string phoneNumber, string message, CancellationToken ct)
    {
        var normalizedPhone = NormalizeEthiopianPhone(phoneNumber);
        var messageId = $"sms_{Guid.NewGuid():N}";

        _logger.LogInformation("SMS dispatched to {Phone} (Length: {Length} chars): {Message}",
            MaskPhone(normalizedPhone), message.Length, message);

        return Task.FromResult(Result<string>.Ok(messageId));
    }

    private static string NormalizeEthiopianPhone(string phone)
    {
        var cleaned = Regex.Replace(phone.Trim(), @"[^\d\+]", "");
        if (cleaned.StartsWith("09")) return "+2519" + cleaned[2..];
        if (cleaned.StartsWith("07")) return "+2517" + cleaned[2..];
        if (cleaned.StartsWith("+251")) return cleaned;
        return "+251" + cleaned;
    }

    private static string MaskPhone(string phone)
    {
        if (phone.Length < 7) return phone;
        return $"{phone[..4]}***{phone[^2..]}";
    }
}
