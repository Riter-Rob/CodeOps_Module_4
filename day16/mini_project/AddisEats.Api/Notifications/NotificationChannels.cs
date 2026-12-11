using AddisEats.Api.Common;

namespace AddisEats.Api.Notifications;

public interface INotificationChannel
{
    string Name { get; }
    bool CanHandle(NotificationRecipient recipient);
    Task<Result<string>> SendAsync(Notification notification, CancellationToken ct);
}

public class EmailChannel : INotificationChannel
{
    private readonly IEmailSender _emailSender;

    public EmailChannel(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public string Name => "Email";

    public bool CanHandle(NotificationRecipient recipient)
        => !string.IsNullOrWhiteSpace(recipient.Email);

    public Task<Result<string>> SendAsync(Notification notification, CancellationToken ct)
    {
        var emailMessage = new EmailMessage(
            notification.Recipient.Email!,
            notification.Subject,
            notification.HtmlBody,
            notification.TextBody
        );
        return _emailSender.SendAsync(emailMessage, ct);
    }
}

public class SmsChannel : INotificationChannel
{
    private readonly ISmsSender _smsSender;

    public SmsChannel(ISmsSender smsSender)
    {
        _smsSender = smsSender;
    }

    public string Name => "SMS";

    public bool CanHandle(NotificationRecipient recipient)
        => !string.IsNullOrWhiteSpace(recipient.Phone);

    public Task<Result<string>> SendAsync(Notification notification, CancellationToken ct)
    {
        return _smsSender.SendAsync(notification.Recipient.Phone!, notification.TextBody, ct);
    }
}
