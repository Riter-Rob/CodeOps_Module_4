using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Result<Order> PlaceOrder(CreateOrderRequest req, int customerId);
    Result<Order> UpdateStatus(int id, OrderStatus newStatus);
    Result<bool> CancelOrder(int id);
    IReadOnlyList<string> GetReferencedPhotoNames();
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

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Result<Order> PlaceOrder(CreateOrderRequest req, int customerId)
    {
        var restaurant = _restaurantService.GetById(req.RestaurantId);
        if (restaurant is null)
        {
            _logger.LogWarning("Order creation rejected: restaurant {RestaurantId} not found", req.RestaurantId);
            return Result<Order>.Fail("RESTAURANT_NOT_FOUND", $"Restaurant #{req.RestaurantId} does not exist.", 404);
        }

        if (!restaurant.IsActive)
        {
            _logger.LogWarning("Order creation rejected: restaurant {RestaurantId} is inactive", req.RestaurantId);
            return Result<Order>.Fail("RESTAURANT_CLOSED", "This restaurant is currently closed.", 409);
        }

        var menu = restaurant.MenuItems;
        var orderItems = new List<OrderItem>();

        foreach (var itemReq in req.Items)
        {
            var menuItem = menu.FirstOrDefault(m => m.Id == itemReq.MenuItemId);
            if (menuItem is null)
            {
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
            CustomerId = customerId,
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
        _logger.LogInformation("Order {OrderId} placed by Customer {CustomerId} for {TotalEtb} ETB in {Area}",
            order.Id, customerId, order.TotalEtb, order.Area);

        return Result<Order>.Ok(order);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus newStatus)
    {
        var order = GetById(id);
        if (order is null)
        {
            return Result<Order>.Fail("ORDER_NOT_FOUND", $"Order #{id} does not exist.", 404);
        }

        if (order.Status == OrderStatus.Delivered && newStatus == OrderStatus.Cancelled)
        {
            return Result<Order>.Fail("ORDER_ALREADY_DELIVERED", "Delivered orders cannot be cancelled.", 409);
        }

        order.Status = newStatus;
        order.Version++;
        _logger.LogInformation("Order {OrderId} status updated to {NewStatus} (v{Version})", id, newStatus, order.Version);
        return Result<Order>.Ok(order);
    }

    public Result<bool> CancelOrder(int id)
    {
        var order = GetById(id);
        if (order is null)
        {
            return Result<bool>.Fail("ORDER_NOT_FOUND", $"Order #{id} does not exist.", 404);
        }

        if (order.Status == OrderStatus.Delivered)
        {
            return Result<bool>.Fail("ORDER_ALREADY_DELIVERED", "Delivered orders cannot be cancelled.", 409);
        }

        order.Status = OrderStatus.Cancelled;
        _logger.LogInformation("Order {OrderId} cancelled", id);
        return Result<bool>.Ok(true);
    }

    private static string MaskPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 6)
            return phone;
        return $"{phone[..3]}***{phone[^2..]}";
    }

    public IReadOnlyList<string> GetReferencedPhotoNames()
    {
        return _orders
            .Where(o => !string.IsNullOrEmpty(o.ConfirmationPhotoStoredName))
            .Select(o => o.ConfirmationPhotoStoredName!)
            .ToList();
    }
}
