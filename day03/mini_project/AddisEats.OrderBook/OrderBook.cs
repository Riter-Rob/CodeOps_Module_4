namespace AddisEats.OrderBook;

public class OrderBook
{
    private readonly List<Order> _orders = new();

    public void Add(Order order)
    {
        _orders.Add(order);
    }

    public int Count => _orders.Count;

    public IEnumerable<Order> GetOrdersByAreaDescending(string area)
    {
        return _orders
            .Where(o => string.Equals(o.Area, area, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(o => o.Total);
    }

    public decimal GetTotalRevenue()
    {
        return _orders.Sum(o => o.Total);
    }

    public string GetBusiestCategory()
    {
        return _orders
            .SelectMany(o => o.Lines)
            .GroupBy(line => line.Item.Category)
            .OrderByDescending(group => group.Sum(l => l.Quantity))
            .Select(group => group.Key)
            .FirstOrDefault() ?? "None";
    }

    public IEnumerable<Order> GetPage(int pageNumber, int pageSize = 5)
    {
        int skipCount = (pageNumber - 1) * pageSize;
        return _orders
            .OrderBy(o => o.Id)
            .Skip(skipCount)
            .Take(pageSize);
    }
}
