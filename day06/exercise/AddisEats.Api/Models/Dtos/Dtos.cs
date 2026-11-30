namespace AddisEats.Api.Models.Dtos;

public record RestaurantDto(int Id, string Name, string Area, decimal DeliveryFeeEtb);
public record MenuItemDto(int Id, string Name, string Category, decimal PriceEtb);

public record OrderItemDto(int MenuItemId, string Name, int Quantity, decimal UnitPriceEtb, decimal LineTotalEtb);
public record OrderDto(int Id, int RestaurantId, string CustomerName, string Area, string Status, DateTime PlacedOn, decimal TotalEtb, List<OrderItemDto> Items);

public record CreateOrderItemRequest(int MenuItemId, int Quantity);
public record CreateOrderRequest(int RestaurantId, string CustomerName, string Area, List<CreateOrderItemRequest> Items);

public record UpdateOrderStatusRequest(string Status);
