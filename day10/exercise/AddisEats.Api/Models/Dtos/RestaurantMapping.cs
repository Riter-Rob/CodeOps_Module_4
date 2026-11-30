namespace AddisEats.Api.Models.Dtos;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);

    public static MenuItemDto ToDto(this MenuItem m)
        => new(m.Id, m.Name, m.Category, m.PriceEtb);

    public static OrderDto ToDto(this Order o)
        => new(
            o.Id,
            o.RestaurantId,
            o.CustomerName,
            o.Area,
            MaskPhone(o.Phone),
            o.Status.ToString(),
            o.PlacedOn,
            o.TotalEtb,
            o.Items.Select(i => new OrderItemDto(i.MenuItemId, i.Name, i.Quantity, i.UnitPriceEtb, i.LineTotalEtb)).ToList()
        );

    public static string MaskPhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone) || phone.Length < 6)
            return phone;
        return $"{phone[..3]}***{phone[^2..]}";
    }
}
