namespace AddisEats.OrderBook;

public class Order
{
    public int Id { get; init; }
    public string Customer { get; init; } = "";
    public string Area { get; init; } = "";
    public DateTime PlacedOn { get; init; } = DateTime.UtcNow;
    public List<OrderLine> Lines { get; } = new();

    public decimal Total => Lines.Sum(line => line.LineTotal);

    public Order(int id, string customer, string area)
    {
        Id = id;
        Customer = customer;
        Area = area;
    }

    public void AddLine(MenuItem item, int quantity)
    {
        Lines.Add(new OrderLine(item, quantity));
    }
}
