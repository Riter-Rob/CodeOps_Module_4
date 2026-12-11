using Microsoft.AspNetCore.SignalR;
using AddisEats.Api.Hubs;
using AddisEats.Api.Models;

namespace AddisEats.Api.Notifications;

public record OrderStatusPushDto(int OrderId, string Status, int Version, DateTime UpdatedAtUtc);

public interface IOrderNotifier
{
    Task StatusChangedAsync(int orderId, OrderStatus status, int version, CancellationToken ct);
}

public class OrderNotifier : IOrderNotifier
{
    private readonly IHubContext<OrderHub> _hub;
    private readonly ILogger<OrderNotifier> _logger;

    public OrderNotifier(IHubContext<OrderHub> hub, ILogger<OrderNotifier> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public async Task StatusChangedAsync(int orderId, OrderStatus status, int version, CancellationToken ct)
    {
        var payload = new OrderStatusPushDto(orderId, status.ToString(), version, DateTime.UtcNow);
        await _hub.Clients
            .Group(HubEvents.OrderGroupName(orderId))
            .SendAsync(HubEvents.OrderStatusChanged, payload, ct);

        _logger.LogInformation("Pushed {Event} for order {OrderId} (v{Version}: {Status})",
            HubEvents.OrderStatusChanged, orderId, version, status);
    }
}
