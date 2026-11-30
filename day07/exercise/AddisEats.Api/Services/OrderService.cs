using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order? GetById(int id);
    Order PlaceOrder(CreateOrderRequest req);
    bool UpdateStatus(int id, OrderStatus newStatus);
    bool CancelOrder(int id);
}

public class OrderService : IOrderService
{
    private readonly List<Order> _orders = new();
    private readonly IRestaurantService _restaurantService;

    public OrderService(IRestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
    }

    public Order? GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

    public Order PlaceOrder(CreateOrderRequest req)
    {
        int newId = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 101;
        var order = new Order
        {
            Id = newId,
            RestaurantId = req.RestaurantId,
            CustomerName = req.CustomerName,
            Area = req.Area,
            Status = OrderStatus.Placed,
            PlacedOn = DateTime.UtcNow
        };

        var restaurant = _restaurantService.GetById(req.RestaurantId);
        var menu = restaurant?.MenuItems ?? new List<MenuItem>();

        foreach (var itemReq in req.Items)
        {
            var menuItem = menu.FirstOrDefault(m => m.Id == itemReq.MenuItemId);
            order.Items.Add(new OrderItem
            {
                MenuItemId = itemReq.MenuItemId,
                Name = menuItem?.Name ?? "Item",
                Quantity = itemReq.Quantity,
                UnitPriceEtb = menuItem?.PriceEtb ?? 200m
            });
        }

        _orders.Add(order);
        return order;
    }

    public bool UpdateStatus(int id, OrderStatus newStatus)
    {
        var order = GetById(id);
        if (order is null) return false;

        order.Status = newStatus;
        return true;
    }

    public bool CancelOrder(int id)
    {
        var order = GetById(id);
        if (order is null) return false;

        order.Status = OrderStatus.Cancelled;
        return true;
    }
}
