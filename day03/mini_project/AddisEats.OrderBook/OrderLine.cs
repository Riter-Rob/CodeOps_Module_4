namespace AddisEats.OrderBook;

public record OrderLine
{
    public MenuItem Item { get; init; }
    public int Quantity { get; init; }

    public decimal LineTotal => Item.PriceEtb * Quantity;

    public OrderLine(MenuItem item, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive.");
        }

        Item = item;
        Quantity = quantity;
    }
}
