using AddisEats.OrderBook;

var doroWat   = new MenuItem(1, "Doro Wat Special", "Traditional", 450.00m);
var shiro     = new MenuItem(2, "Shiro Tegabino",   "Vegetarian",  180.00m);
var beefTibs  = new MenuItem(3, "Special Beef Tibs", "Meat",       380.00m);
var kitfo     = new MenuItem(4, "Kitfo Special",    "Meat",        420.00m);
var beyaynetu = new MenuItem(5, "Yetsom Beyaynetu", "Vegetarian",  220.00m);
var coffee    = new MenuItem(6, "Jebena Buna",      "Beverages",    50.00m);

var book = new OrderBook();

var o1 = new Order(1, "Dawit Tesfaye", "Bole");
o1.AddLine(doroWat, 2);
o1.AddLine(coffee, 2);
book.Add(o1);

var o2 = new Order(2, "Almaz Bekele", "Piassa");
o2.AddLine(shiro, 1);
o2.AddLine(beyaynetu, 1);
book.Add(o2);

var o3 = new Order(3, "Abebe Bikila", "Bole");
o3.AddLine(kitfo, 3);
book.Add(o3);

var o4 = new Order(4, "Sara Haile", "Kazanchis");
o4.AddLine(beefTibs, 2);
o4.AddLine(coffee, 4);
book.Add(o4);

var o5 = new Order(5, "Yonas Mamo", "Bole");
o5.AddLine(shiro, 3);
book.Add(o5);

var o6 = new Order(6, "Beti Girma", "CMC");
o6.AddLine(doroWat, 1);
o6.AddLine(beefTibs, 1);
book.Add(o6);

var o7 = new Order(7, "Mulugeta Kassa", "Piassa");
o7.AddLine(kitfo, 1);
o7.AddLine(coffee, 2);
book.Add(o7);

var o8 = new Order(8, "Ermias Asfaw", "Bole");
o8.AddLine(beefTibs, 3);
o8.AddLine(doroWat, 2);
book.Add(o8);

var o9 = new Order(9, "Helen Tadesse", "Kazanchis");
o9.AddLine(beyaynetu, 2);
book.Add(o9);

var o10 = new Order(10, "Kidus Yohannes", "Bole");
o10.AddLine(kitfo, 2);
o10.AddLine(coffee, 3);
book.Add(o10);

var o11 = new Order(11, "Selam Fikru", "Sarbet");
o11.AddLine(doroWat, 1);
book.Add(o11);

var o12 = new Order(12, "Tigist Alemu", "Piassa");
o12.AddLine(beefTibs, 2);
book.Add(o12);

Console.WriteLine("Orders in Bole by total descending:");
foreach (var order in book.GetOrdersByAreaDescending("Bole"))
{
    Console.WriteLine($"Order #{order.Id} - {order.Customer}: {order.Total:N2} ETB");
}
Console.WriteLine();

Console.WriteLine($"Total revenue: {book.GetTotalRevenue():N2} ETB");
Console.WriteLine($"Busiest category: {book.GetBusiestCategory()}");
Console.WriteLine();

Console.WriteLine("Page 1:");
foreach (var order in book.GetPage(1, 5))
{
    Console.WriteLine($"Order #{order.Id}: {order.Customer} ({order.Total:N2} ETB)");
}

Console.WriteLine("\nPage 2:");
foreach (var order in book.GetPage(2, 5))
{
    Console.WriteLine($"Order #{order.Id}: {order.Customer} ({order.Total:N2} ETB)");
}
Console.WriteLine();

var emptyBook = new OrderBook();
Console.WriteLine($"Empty order book busiest category: {emptyBook.GetBusiestCategory()}");

try
{
    var badItem = new MenuItem(99, "Free Item", "Test", 0m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation caught: {ex.Message}");
}

try
{
    var badLine = new OrderLine(doroWat, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Validation caught: {ex.Message}");
}
