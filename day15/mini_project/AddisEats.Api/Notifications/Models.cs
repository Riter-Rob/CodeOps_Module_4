namespace AddisEats.Api.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody
);

public record NotificationRecipient(
    int UserId,
    string Name,
    string? Email,
    string? Phone
);

public record Notification(
    string EventType,
    NotificationRecipient Recipient,
    string Subject,
    string HtmlBody,
    string TextBody,
    string IdempotencyKey
);

public class NotificationPreference
{
    public int UserId { get; init; }
    public string Kind { get; init; } = "OrderStatus";
    public bool Email { get; set; } = true;
    public bool Sms { get; set; } = true;
}
