Console.WriteLine("Roba");
Console.WriteLine(DateTime.Now.ToString("dd MMM yyyy"));
Console.WriteLine("CodeOps Module 4 — .NET track");
Console.WriteLine();

// Exercise 3
int orderId = 14;
long lifetimeOrders = 2500000000L;
decimal mealPrice = 480.50m;
double deliveryLatitude = 9.012345;
bool isRestaurantOpen = true;
char branchCode = 'B';
string customerName = "Dawit Tesfaye";
DateTime orderPlacedAt = DateTime.UtcNow;

Console.WriteLine($"int: {orderId}");
Console.WriteLine($"long: {lifetimeOrders}");
Console.WriteLine($"decimal: {mealPrice} ETB");
Console.WriteLine($"double: {deliveryLatitude}");
Console.WriteLine($"bool: {isRestaurantOpen}");
Console.WriteLine($"char: {branchCode}");
Console.WriteLine($"string: {customerName}");
Console.WriteLine($"DateTime: {orderPlacedAt:dd MMM yyyy HH:mm:ss} UTC");
Console.WriteLine();

// Exercise 4
decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine($"Subtotal: {subtotal,10:N2} ETB");
Console.WriteLine($"Delivery: {deliveryFee,10:N2} ETB");
Console.WriteLine($"Total:    {total,10:N2} ETB");
Console.WriteLine();

// Exercise 5
int intResult = 7 / 2;
decimal decimalResult = (decimal)7 / 2;

Console.WriteLine($"7 / 2 as int = {intResult}");
Console.WriteLine($"7 / 2 as decimal = {decimalResult}");
// Use (decimal)fee / 3 so division does not truncate and lose santims.
Console.WriteLine();

// Exercise 6
// Value types copy the data, so changing b does not change a
int a = 120;
int b = a;
b = 140;
Console.WriteLine($"a: {a}, b: {b}");

// Reference types copy the memory pointer, so list1 and list2 point to the same list
var list1 = new List<string> { "Bole" };
var list2 = list1;
list2.Add("Piassa");
Console.WriteLine($"list1: {string.Join(", ", list1)}");
Console.WriteLine($"list2: {string.Join(", ", list2)}");
Console.WriteLine();

// Exercise 7
string? deliveryNote = null;

if (deliveryNote != null)
{
    Console.WriteLine(deliveryNote.Length);
}
else
{
    Console.WriteLine("null");
}

Console.WriteLine((deliveryNote ?? "").Length);
Console.WriteLine(deliveryNote?.Length.ToString() ?? "null");
Console.WriteLine();

// Exercise 8
void CheckAmount(string? input)
{
    if (decimal.TryParse(input, out decimal amount))
    {
        if (amount <= 0m)
        {
            Console.WriteLine("Amount must be greater than zero.");
        }
        else
        {
            Console.WriteLine($"{amount:N2} ETB");
        }
    }
    else
    {
        Console.WriteLine("Invalid number.");
    }
}

CheckAmount("four hundred");
CheckAmount("480.50");
