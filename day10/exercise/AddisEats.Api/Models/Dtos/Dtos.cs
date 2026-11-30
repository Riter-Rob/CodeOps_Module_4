using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

/// <summary>Public representation of a restaurant.</summary>
/// <param name="Id" example="1">Unique restaurant identifier.</param>
/// <param name="Name" example="Yod Abyssinia">Restaurant display name.</param>
/// <param name="Area" example="Bole">Delivery neighborhood in Addis Ababa.</param>
/// <param name="DeliveryFeeEtb" example="50.00">Standard delivery fee in ETB.</param>
public record RestaurantDto(int Id, string Name, string Area, decimal DeliveryFeeEtb);

/// <summary>Public representation of a restaurant menu item.</summary>
/// <param name="Id" example="1">Menu item ID.</param>
/// <param name="Name" example="Special Doro Wat">Dish name.</param>
/// <param name="Category" example="Traditional">Category.</param>
/// <param name="PriceEtb" example="450.00">Price in Ethiopian Birr.</param>
public record MenuItemDto(int Id, string Name, string Category, decimal PriceEtb);

/// <summary>Order line item summary.</summary>
/// <param name="MenuItemId" example="1">Menu item identifier.</param>
/// <param name="Name" example="Special Doro Wat">Dish name.</param>
/// <param name="Quantity" example="2">Quantity ordered.</param>
/// <param name="UnitPriceEtb" example="450.00">Unit price in ETB.</param>
/// <param name="LineTotalEtb" example="900.00">Total line price in ETB.</param>
public record OrderItemDto(int MenuItemId, string Name, int Quantity, decimal UnitPriceEtb, decimal LineTotalEtb);

/// <summary>Public representation of a placed order.</summary>
/// <param name="Id" example="101">Order identifier.</param>
/// <param name="RestaurantId" example="1">Restaurant identifier.</param>
/// <param name="CustomerName" example="Dawit Tesfaye">Customer name.</param>
/// <param name="Area" example="Bole">Delivery area.</param>
/// <param name="Phone" example="091***44">Masked customer phone.</param>
/// <param name="Status" example="Placed">Current delivery status.</param>
/// <param name="PlacedOn">Timestamp of order creation.</param>
/// <param name="TotalEtb" example="950.00">Total order cost in ETB.</param>
/// <param name="Items">List of ordered items.</param>
public record OrderDto(
    int Id,
    int RestaurantId,
    string CustomerName,
    string Area,
    string Phone,
    string Status,
    DateTime PlacedOn,
    decimal TotalEtb,
    List<OrderItemDto> Items
);

/// <summary>Single item payload for placing an order.</summary>
public class CreateOrderItemRequest
{
    /// <summary>ID of the menu item.</summary>
    /// <example>1</example>
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A valid menu item ID is required.")]
    public int MenuItemId { get; set; }

    /// <summary>Quantity of portions to order (1 to 50).</summary>
    /// <example>2</example>
    [Required]
    [Range(1, 50, ErrorMessage = "Item quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

/// <summary>Request payload to place a new food order.</summary>
public class CreateOrderRequest : IValidatableObject
{
    /// <summary>Target restaurant identifier.</summary>
    /// <example>1</example>
    [Required(ErrorMessage = "Restaurant ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    /// <summary>Full name of the customer placing the order.</summary>
    /// <example>Dawit Tesfaye</example>
    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 60 characters.")]
    public string CustomerName { get; set; } = "";

    /// <summary>Delivery neighborhood in Addis Ababa.</summary>
    /// <example>Bole</example>
    [Required(ErrorMessage = "Delivery area is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "A delivery area is required.")]
    public string Area { get; set; } = "";

    /// <summary>Contact phone number in Ethiopian format.</summary>
    /// <example>0911223344</example>
    [Required(ErrorMessage = "Phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    /// <summary>Ordered items list.</summary>
    [Required(ErrorMessage = "Order items are required.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<CreateOrderItemRequest> Items { get; set; } = new();

    /// <summary>Whether this is a scheduled order.</summary>
    /// <example>false</example>
    public bool IsScheduled { get; set; }

    /// <summary>Optional delivery date/time if scheduled.</summary>
    public DateTime? ScheduledFor { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsScheduled && ScheduledFor is null)
        {
            yield return new ValidationResult("A scheduled delivery time is required when scheduling an order.", new[] { nameof(ScheduledFor) });
        }

        if (IsScheduled && ScheduledFor.HasValue && ScheduledFor.Value <= DateTime.UtcNow)
        {
            yield return new ValidationResult("Scheduled time must be in the future.", new[] { nameof(ScheduledFor) });
        }
    }
}

/// <summary>Request payload to update an order status.</summary>
public class UpdateOrderStatusRequest
{
    /// <summary>New status value.</summary>
    /// <example>Preparing</example>
    [Required]
    public string Status { get; set; } = "";
}

/// <summary>Query filters and pagination parameters for restaurants.</summary>
public class RestaurantQuery
{
    /// <summary>Neighborhood filter.</summary>
    /// <example>Bole</example>
    public string? Area { get; set; }

    /// <summary>Multiple neighborhoods filter.</summary>
    public List<string> Areas { get; set; } = new();

    /// <summary>Maximum delivery fee filter in ETB.</summary>
    /// <example>60.00</example>
    public decimal? MaxFeeEtb { get; set; }

    /// <summary>Page number (1-based).</summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>Page size limit (capped at 50).</summary>
    /// <example>20</example>
    public int Limit { get; set; } = 20;
}
