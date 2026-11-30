namespace AddisEats.Api.Models;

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
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public DateTime PlacedOn { get; init; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalEtb => Items.Sum(i => i.LineTotalEtb);
}
