using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using AddisEats.Api.Authorization;
using AddisEats.Api.Services;

namespace AddisEats.Api.Hubs;

public static class HubEvents
{
    public const string OrderStatusChanged = "OrderStatusChanged";
    public static string OrderGroupName(int orderId) => $"order-{orderId}";
}

[Authorize]
public class OrderHub : Hub
{
    private readonly IOrderService _orders;
    private readonly IAuthorizationService _auth;
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(IOrderService orders, IAuthorizationService auth, ILogger<OrderHub> logger)
    {
        _orders = orders;
        _auth = auth;
        _logger = logger;
    }

    public async Task Watch(int orderId)
    {
        var order = _orders.GetById(orderId);
        if (order is null)
        {
            throw new HubException("Order not found.");
        }

        var result = await _auth.AuthorizeAsync(Context.User!, order, OrderOperations.Read);
        if (!result.Succeeded)
        {
            throw new HubException("Not permitted.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, HubEvents.OrderGroupName(orderId));
        _logger.LogInformation("Connection {ConnectionId} joined group {GroupName}",
            Context.ConnectionId, HubEvents.OrderGroupName(orderId));
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("SignalR client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("SignalR client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
