namespace AddisEats.Catalog;

public class Order
{
    public int Id { get; init; }
    public string CustomerName { get; init; } = "";
    public string Area { get; init; } = "";
    public decimal Subtotal { get; init; }
    public DateTime PlacedOn { get; init; }

    public Order(int id, string customerName, string area, decimal subtotal, DateTime placedOn)
    {
        Id = id;
        CustomerName = customerName;
        Area = area;
        Subtotal = subtotal;
        PlacedOn = placedOn;
    }
}
