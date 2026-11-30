using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Result<Order> PlaceOrder(CreateOrderRequest req);
    Result<Order> UpdateStatus(int id, OrderStatus newStatus);
    Result<bool> CancelOrder(int id);
}

public class OrderService : IOrderService
{
    private readonly List<Order> _orders = new();
    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IRestaurantService restaurantService, ILogger<OrderService> logger)
    {
        _restaurantService = restaurantService;
        _logger = logger;
    }

    public Order? GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found", id);
        }
        else
        {
            _logger.LogDebug("Fetched order {OrderId} with status {Status}", id, order.Status);
        }
        return order;
    }

    public Result<Order> PlaceOrder(CreateOrderRequest req)
    {
        var restaurant = _restaurantService.GetById(req.RestaurantId);
        if (restaurant is null)
        {
            _logger.LogWarning("Order placement rejected: restaurant {RestaurantId} not found", req.RestaurantId);
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", $"Restaurant #{req.RestaurantId} does not exist.", 404);
        }

        if (!restaurant.IsActive)
        {
            _logger.LogWarning("Order placement rejected: restaurant {RestaurantId} is inactive", req.RestaurantId);
            return Result<Order>.Fail("RESTAURANT_CLOSED", "This restaurant is currently closed.", 409);
        }

        var menu = restaurant.MenuItems;
        var orderItems = new List<OrderItem>();

        foreach (var itemReq in req.Items)
        {
            var menuItem = menu.FirstOrDefault(m => m.Id == itemReq.MenuItemId);
            if (menuItem is null)
            {
                _logger.LogWarning("Order placement rejected: menu item {MenuItemId} not found in restaurant {RestaurantId}",
                    itemReq.MenuItemId, req.RestaurantId);
                return Result<Order>.Fail("MENU_ITEM_NOT_FOUND", $"Menu item #{itemReq.MenuItemId} does not belong to restaurant #{req.RestaurantId}.", 422);
            }

            orderItems.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                Name = menuItem.Name,
                Quantity = itemReq.Quantity,
                UnitPriceEtb = menuItem.PriceEtb
            });
        }

        int newId = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 101;
        var order = new Order
        {
            Id = newId,
            RestaurantId = req.RestaurantId,
            CustomerName = req.CustomerName,
            Area = req.Area,
            Phone = req.Phone,
            Status = OrderStatus.Placed,
            PlacedOn = DateTime.UtcNow,
            IsScheduled = req.IsScheduled,
            ScheduledFor = req.ScheduledFor,
            Items = orderItems
        };

        _orders.Add(order);

        string maskedPhone = MaskPhone(order.Phone);
        _logger.LogInformation("Order {OrderId} placed for {TotalEtb} ETB in {Area} (Customer: {CustomerName}, Phone: {MaskedPhone})",
            order.Id, order.TotalEtb, order.Area, order.CustomerName, maskedPhone);

        return Result<Order>.Ok(order);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus newStatus)
    {
        var order = GetById(id);
        if (order is null)
        {
            _logger.LogWarning("Cannot update status: order {OrderId} not found", id);
            return Result<Order>.Fail("ORDER_NOT_FOUND", $"Order #{id} does not exist.", 404);
        }

        if (order.Status == OrderStatus.Delivered && newStatus == OrderStatus.Cancelled)
        {
            _logger.LogWarning("Invalid transition: order {OrderId} is already delivered and cannot be cancelled", id);
            return Result<Order>.Fail("ORDER_ALREADY_DELIVERED", "Delivered orders cannot be cancelled.", 409);
        }

        var oldStatus = order.Status;
        order.Status = newStatus;
        _logger.LogInformation("Order {OrderId} status changed from {OldStatus} to {NewStatus}", id, oldStatus, newStatus);
        return Result<Order>.Ok(order);
    }

    public Result<bool> CancelOrder(int id)
    {
        var order = GetById(id);
        if (order is null)
        {
            _logger.LogWarning("Cannot cancel order: order {OrderId} not found", id);
            return Result<bool>.Fail("ORDER_NOT_FOUND", $"Order #{id} does not exist.", 404);
        }

        if (order.Status == OrderStatus.Delivered)
        {
            _logger.LogWarning("Cannot cancel order {OrderId}: already delivered", id);
            return Result<bool>.Fail("ORDER_ALREADY_DELIVERED", "Delivered orders cannot be cancelled.", 409);
        }

        order.Status = OrderStatus.Cancelled;
        _logger.LogInformation("Order {OrderId} has been cancelled", id);
        return Result<bool>.Ok(true);
    }

    private static string MaskPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 6)
            return phone;
        return $"{phone[..3]}***{phone[^2..]}";
    }
}
