namespace AddisEats.Api.Models.Dtos;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);

    public static MenuItemDto ToDto(this MenuItem m)
        => new(m.Id, m.Name, m.Category, m.PriceEtb);
}
