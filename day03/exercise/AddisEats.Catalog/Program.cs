using AddisEats.Catalog;

// Exercise 1
decimal DeliveryFee(string area, bool isVip = false)
{
    if (isVip) return 0m;

    return area switch
    {
        "Bole"      => 50m,
        "Piassa"    => 65m,
        "Kazanchis" => 60m,
        _           => 80m
    };
}

decimal fee1 = DeliveryFee("Bole", true);
decimal fee2 = DeliveryFee("Piassa", isVip: false);
decimal fee3 = DeliveryFee("Kazanchis");

Console.WriteLine($"DeliveryFee positional: {fee1:N2} ETB");
Console.WriteLine($"DeliveryFee named: {fee2:N2} ETB");
Console.WriteLine($"DeliveryFee default: {fee3:N2} ETB");
Console.WriteLine();

// Exercise 2
OrderDescriptor.Describe(101);
OrderDescriptor.Describe("Yod Abyssinia");
OrderDescriptor.Describe(450.50m);
// Adding a fourth method differing only by return type fails with CS0111:
// Type 'OrderDescriptor' already defines a member called 'Describe' with the same parameter types
Console.WriteLine();

// Exercise 3
var restaurant = new Restaurant
{
    Id = 14,
    Name = "Kategna",
    Area = "Bole"
};
Console.WriteLine(restaurant.DisplayName);
restaurant.Name = "Kategna Lounge";
Console.WriteLine(restaurant.DisplayName);
Console.WriteLine();

// Exercise 4
var record1 = new Customer("Dawit Tesfaye", "+251911223344");
var record2 = new Customer("Dawit Tesfaye", "+251911223344");
Console.WriteLine($"Record equality: {record1 == record2}");

var class1 = new CustomerClass("Dawit Tesfaye", "+251911223344");
var class2 = new CustomerClass("Dawit Tesfaye", "+251911223344");
Console.WriteLine($"Class equality: {class1 == class2}");
// Records compare by value while classes compare by reference.
Console.WriteLine();

// Exercise 5
var orders = new List<Order>();
var areas = new[] { "Bole", "Kazanchis", "Piassa", "Gerji" };
var names = new[] { "Almaz", "Dawit", "Abebe", "Sara", "Yonas", "Beti", "Mulu", "Ermias" };

for (int i = 1; i <= 35; i++)
{
    orders.Add(new Order(
        i,
        names[i % names.Length],
        areas[i % areas.Length],
        200m + (i * 25m),
        DateTime.UtcNow.AddMinutes(-i * 10)
    ));
}

var boleOver500 = orders.Where(o => o.Area == "Bole" && o.Subtotal > 500m).ToList();
var sortedNames = orders.Select(o => o.CustomerName).Distinct().OrderBy(n => n).ToList();
decimal kazanchisTotal = orders.Where(o => o.Area == "Kazanchis").Sum(o => o.Subtotal);
var page3 = orders.OrderByDescending(o => o.PlacedOn).Skip(20).Take(10).ToList();

Console.WriteLine($"Bole orders over 500 ETB: {boleOver500.Count}");
Console.WriteLine($"Sorted customer names: {string.Join(", ", sortedNames)}");
Console.WriteLine($"Kazanchis revenue: {kazanchisTotal:N2} ETB");
Console.WriteLine($"Page 3 count: {page3.Count}");
Console.WriteLine();

// Exercise 6
decimal ApplyDiscount(decimal amount, IDiscountPolicy policy) => policy.Apply(amount);

decimal amount = 500.00m;
Console.WriteLine($"Original: {amount:N2} ETB");
Console.WriteLine($"10% off: {ApplyDiscount(amount, new TenPercentDiscount()):N2} ETB");
Console.WriteLine($"50 ETB off: {ApplyDiscount(amount, new FiftyEtbDiscount()):N2} ETB");
Console.WriteLine($"20% off: {ApplyDiscount(amount, new VipTwentyPercentDiscount()):N2} ETB");
Console.WriteLine();

// Exercise 7
void CheckPositiveAmount(decimal amountEtb)
{
    if (amountEtb <= 0m)
    {
        throw new ArgumentException("Amount must be positive.");
    }
}

void RunTest(decimal testVal)
{
    try
    {
        CheckPositiveAmount(testVal);
        Console.WriteLine($"Success: {testVal:N2} ETB");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Caught: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Finally executed.");
    }
}

RunTest(-10m);
RunTest(100m);

public static class OrderDescriptor
{
    public static void Describe(int id) => Console.WriteLine($"Id: {id}");
    public static void Describe(string name) => Console.WriteLine($"Name: {name}");
    public static void Describe(decimal amount) => Console.WriteLine($"Amount: {amount:N2} ETB");
}
