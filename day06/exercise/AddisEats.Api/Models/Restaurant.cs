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
