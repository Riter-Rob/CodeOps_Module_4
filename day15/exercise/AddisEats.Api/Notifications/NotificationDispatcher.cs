using System.Net;
using AddisEats.Api.Common;
using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

public static class NotificationFormatting
{
    private static readonly TimeZoneInfo AddisTz =
        TimeZoneInfo.CreateCustomTimeZone("Addis_Ababa", TimeSpan.FromHours(3), "Addis Ababa Time", "EAT");

    public static string FormatMoney(decimal amount) => $"{amount:N2} ETB";

    public static string FormatAddisTime(DateTime utcTime)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcTime, AddisTz);
        return local.ToString("HH:mm, d MMMM yyyy");
    }

    public static string FormatOrderRef(int orderId, DateTime utcTime)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcTime, AddisTz);
        return $"AE-{local:yyyy}-{orderId:D4}";
    }

    public static string HtmlEncode(string? text) => WebUtility.HtmlEncode(text ?? string.Empty);
}

public interface INotificationDispatcher
{
    Task DispatchOrderPlacedAsync(Order order, string restaurantEmail, CancellationToken ct);
    Task DispatchStatusUpdateAsync(Order order, OrderStatus newStatus, CancellationToken ct);
}

public class NotificationDispatcher : INotificationDispatcher
{
    private readonly IEnumerable<INotificationChannel> _channels;
    private readonly HashSet<string> _processedIdempotencyKeys = new();
    private readonly List<Notification> _deadLetterQueue = new();
    private readonly ILogger<NotificationDispatcher> _logger;

    public NotificationDispatcher(IEnumerable<INotificationChannel> channels, ILogger<NotificationDispatcher> logger)
    {
        _channels = channels;
        _logger = logger;
    }

    public async Task DispatchOrderPlacedAsync(Order order, string restaurantEmail, CancellationToken ct)
    {
        var orderRef = NotificationFormatting.FormatOrderRef(order.Id, order.PlacedOn);
        var totalStr = NotificationFormatting.FormatMoney(order.TotalEtb);
        var timeStr = NotificationFormatting.FormatAddisTime(order.PlacedOn);
        var safeCustomer = NotificationFormatting.HtmlEncode(order.CustomerName);
        var safeArea = NotificationFormatting.HtmlEncode(order.Area);

        // 1. Customer notification
        var customerRecipient = new NotificationRecipient(order.CustomerId, order.CustomerName, $"{order.CustomerId}@example.com", order.Phone);
        var customerNotification = new Notification(
            "OrderPlaced",
            customerRecipient,
            "Your Addis Eats Order Confirmation", // Generic subject line - no personal data
            $@"<h2>Order Confirmed!</h2>
<p>Dear {safeCustomer},</p>
<p>Your order <strong>{orderRef}</strong> for <strong>{totalStr}</strong> has been received at {timeStr}.</p>
<p>Delivering to: {safeArea}</p>",
            $"Addis Eats: Order {orderRef} confirmed ({totalStr}). Arriving in {order.Area} soon.",
            $"{order.Id}:OrderPlaced:Customer"
        );

        // 2. Restaurant notification
        var restaurantRecipient = new NotificationRecipient(order.RestaurantId, "Restaurant Manager", restaurantEmail, null);
        var restaurantNotification = new Notification(
            "OrderPlaced",
            restaurantRecipient,
            "New Order Received - Addis Eats",
            $@"<h2>New Order Alert</h2>
<p>New order <strong>{orderRef}</strong> placed for <strong>{totalStr}</strong>.</p>
<p>Items ordered: {order.Items.Count} item(s).</p>",
            $"Addis Eats: New order {orderRef} received ({totalStr}). Total items: {order.Items.Count}.",
            $"{order.Id}:OrderPlaced:Restaurant"
        );

        await SendWithIdempotencyAndRetryAsync(customerNotification, ct);
        await SendWithIdempotencyAndRetryAsync(restaurantNotification, ct);
    }

    public async Task DispatchStatusUpdateAsync(Order order, OrderStatus newStatus, CancellationToken ct)
    {
        var orderRef = NotificationFormatting.FormatOrderRef(order.Id, order.PlacedOn);
        var safeCustomer = NotificationFormatting.HtmlEncode(order.CustomerName);

        var recipient = new NotificationRecipient(order.CustomerId, order.CustomerName, $"{order.CustomerId}@example.com", order.Phone);
        var notification = new Notification(
            "OrderStatusChanged",
            recipient,
            "Addis Eats Order Status Update",
            $@"<h2>Order Update</h2>
<p>Dear {safeCustomer},</p>
<p>Your order <strong>{orderRef}</strong> is now: <strong>{newStatus}</strong>.</p>",
            $"Addis Eats: Order {orderRef} is now {newStatus}.",
            $"{order.Id}:Status:{newStatus}"
        );

        await SendWithIdempotencyAndRetryAsync(notification, ct);
    }

    private async Task SendWithIdempotencyAndRetryAsync(Notification notification, CancellationToken ct)
    {
        lock (_processedIdempotencyKeys)
        {
            if (_processedIdempotencyKeys.Contains(notification.IdempotencyKey))
            {
                _logger.LogInformation("Skipping duplicate notification with IdempotencyKey: {Key}", notification.IdempotencyKey);
                return;
            }
            _processedIdempotencyKeys.Add(notification.IdempotencyKey);
        }

        foreach (var channel in _channels)
        {
            if (!channel.CanHandle(notification.Recipient))
            {
                continue;
            }

            int attempt = 0;
            const int maxAttempts = 3;
            bool sent = false;

            while (attempt < maxAttempts && !sent)
            {
                attempt++;
                try
                {
                    var result = await channel.SendAsync(notification, ct);
                    if (result.IsSuccess)
                    {
                        sent = true;
                        _logger.LogInformation("Notification [{EventType}] sent via {Channel} on attempt {Attempt}",
                            notification.EventType, channel.Name, attempt);
                    }
                    else
                    {
                        _logger.LogWarning("Notification send failed on attempt {Attempt}: {Error}", attempt, result.Error?.Message);
                        await Task.Delay(TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)), ct);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Transient exception delivering notification on attempt {Attempt}", attempt);
                    await Task.Delay(TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt)), ct);
                }
            }

            if (!sent)
            {
                _logger.LogError("Dead-lettering notification [{EventType}] for recipient {UserId} after {MaxAttempts} attempts",
                    notification.EventType, notification.Recipient.UserId, maxAttempts);
                lock (_deadLetterQueue)
                {
                    _deadLetterQueue.Add(notification);
                }
            }
        }
    }
}
