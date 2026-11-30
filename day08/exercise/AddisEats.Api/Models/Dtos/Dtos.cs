using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

public record RestaurantDto(int Id, string Name, string Area, decimal DeliveryFeeEtb);
public record MenuItemDto(int Id, string Name, string Category, decimal PriceEtb);

public record OrderItemDto(int MenuItemId, string Name, int Quantity, decimal UnitPriceEtb, decimal LineTotalEtb);
public record OrderDto(int Id, int RestaurantId, string CustomerName, string Area, string Phone, string Status, DateTime PlacedOn, decimal TotalEtb, List<OrderItemDto> Items);

public class CreateOrderItemRequest
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "A valid menu item ID is required.")]
    public int MenuItemId { get; set; }

    [Required]
    [Range(1, 50, ErrorMessage = "Item quantity must be between 1 and 50.")]
    public int Quantity { get; set; }
}

public class CreateOrderRequest : IValidatableObject
{
    [Required(ErrorMessage = "Restaurant ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Customer name must be between 2 and 60 characters.")]
    public string CustomerName { get; set; } = "";

    [Required(ErrorMessage = "Delivery area is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "A delivery area is required.")]
    public string Area { get; set; } = "";

    [Required(ErrorMessage = "Phone number is required.")]
    [EthiopianMobile]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Order items are required.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<CreateOrderItemRequest> Items { get; set; } = new();

    public bool IsScheduled { get; set; }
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

public class UpdateOrderStatusRequest
{
    [Required]
    public string Status { get; set; } = "";
}

public class RestaurantQuery
{
    public string? Area { get; set; }
    public List<string> Areas { get; set; } = new();
    public decimal? MaxFeeEtb { get; set; }
    public int Page { get; set; } = 1;
    public int Limit { get; set; } = 20;
}
