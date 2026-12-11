using AddisEats.Api.Ai;

namespace AddisEats.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Phone { get; set; } = "";
    public string FullName { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
    public int? RestaurantId { get; set; }
    public bool IsVerified { get; set; } = true;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}

public class RefreshToken
{
    public string Token { get; init; } = "";
    public int UserId { get; init; }
    public DateTime ExpiresUtc { get; init; }
    public DateTime? RevokedUtc { get; set; }
    public string? ReplacedBy { get; set; }
    public bool IsActive => RevokedUtc is null && DateTime.UtcNow < ExpiresUtc;
}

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
    public string? PhotoStoredName { get; set; }
    public string? PhotoOriginalName { get; set; }
    public string? PhotoContentType { get; set; }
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
    public int CustomerId { get; set; }
    public int? CourierId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Area { get; set; } = "";
    public string Phone { get; set; } = "";
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public int Version { get; set; } = 1;
    public DateTime PlacedOn { get; init; } = DateTime.UtcNow;
    public bool IsScheduled { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalEtb => Items.Sum(i => i.LineTotalEtb);
    public string? ConfirmationPhotoStoredName { get; set; }
    public string? ConfirmationPhotoOriginalName { get; set; }
    public string? ConfirmationPhotoContentType { get; set; }
}

public class Complaint
{
    public int Id { get; init; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = "";
    public ComplaintCategory Category { get; set; } = ComplaintCategory.Other;
    public double Confidence { get; set; }
    public bool IsClassified { get; set; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
