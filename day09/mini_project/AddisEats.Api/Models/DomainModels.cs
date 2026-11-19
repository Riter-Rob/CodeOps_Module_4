namespace AddisEats.Api.Models;

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public decimal DeliveryFeeEtb { get; set; }
    public bool IsActive { get; set; } = true;
    public string OwnerPhone { get; set; } = "";
    public decimal CommissionRate { get; set; }
    public List<MenuItem> MenuItems { get; set; } = new();
}

public class MenuItem
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal PriceEtb { get; set; }
}

public enum OrderStatus
{
    Placed,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}

public class OrderItem
{
    public int MenuItemId { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPriceEtb { get; set; }
    public decimal LineTotalEtb => UnitPriceEtb * Quantity;
}

public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Area { get; set; } = "";
    public string Phone { get; set; } = "";
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public DateTime PlacedOn { get; init; } = DateTime.UtcNow;
    public bool IsScheduled { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalEtb => Items.Sum(i => i.LineTotalEtb);
}
