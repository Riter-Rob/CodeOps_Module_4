var topUps = new List<TopUpEntry>();

if (Console.IsInputRedirected)
{
    topUps.Add(new TopUpEntry("Abebe Bikila", "Ethio Telecom", 500.00m));
    topUps.Add(new TopUpEntry("Almaz Ayana", "Safaricom", 1200.00m));
    topUps.Add(new TopUpEntry("Dawit Tesfaye", "Ethio Telecom", 1500.00m));
    topUps.Add(new TopUpEntry("Sara Bekele", "Safaricom", 450.00m));
    topUps.Add(new TopUpEntry("Yonas Haile", "Ethio Telecom", 3000.00m));
}
else
{
    var defaultNames = new[] { "Abebe Bikila", "Almaz Ayana", "Dawit Tesfaye", "Sara Bekele", "Yonas Haile" };
    var defaultNetworks = new[] { "Ethio Telecom", "Safaricom", "Ethio Telecom", "Safaricom", "Ethio Telecom" };
    var defaultAmounts = new[] { 500.00m, 1200.00m, 1500.00m, 450.00m, 3000.00m };

    for (int i = 0; i < 5; i++)
    {
        Console.Write($"Customer name [{defaultNames[i]}]: ");
        string? nameInput = Console.ReadLine();
        string customerName = string.IsNullOrWhiteSpace(nameInput) ? defaultNames[i] : nameInput.Trim();

        Console.Write($"Network (1: Ethio Telecom, 2: Safaricom) [{defaultNetworks[i]}]: ");
        string? netInput = Console.ReadLine();
        string network = netInput?.Trim() switch
        {
            "1" => "Ethio Telecom",
            "2" => "Safaricom",
            _ => defaultNetworks[i]
        };

        decimal amount = 0m;
        bool validAmount = false;

        while (!validAmount)
        {
            Console.Write($"Amount (1 - 5000) [{defaultAmounts[i]}]: ");
            string? amountText = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(amountText))
            {
                amount = defaultAmounts[i];
                validAmount = true;
            }
            else if (!decimal.TryParse(amountText, out amount))
            {
                Console.WriteLine("Please enter a valid number.");
            }
            else if (amount <= 0m || amount > 5000m)
            {
                Console.WriteLine("Amount must be between 1 and 5,000 ETB.");
            }
            else
            {
                validAmount = true;
            }
        }

        topUps.Add(new TopUpEntry(customerName, network, amount));
        Console.WriteLine();
    }
}

Console.WriteLine("--------------------------------------------------------------------------");
Console.WriteLine($"{"Customer",-18} {"Network",-15} {"Amount (ETB)",12} {"Bonus (ETB)",12} {"Total Credit",12}");
Console.WriteLine("--------------------------------------------------------------------------");

decimal grandTotalAmount = 0m;
decimal grandTotalBonus = 0m;
decimal grandTotalCredit = 0m;

foreach (var entry in topUps)
{
    decimal percentageRate = entry.Network switch
    {
        "Ethio Telecom" => 0.05m,
        "Safaricom"     => 0.03m,
        _               => 0.00m
    };

    decimal percentageBonus = entry.Amount * percentageRate;
    decimal extraBonus = entry.Amount >= 1000m ? 20m : 0m;
    decimal totalBonus = percentageBonus + extraBonus;
    decimal totalCredit = entry.Amount + totalBonus;

    grandTotalAmount += entry.Amount;
    grandTotalBonus += totalBonus;
    grandTotalCredit += totalCredit;

    Console.WriteLine($"{entry.CustomerName,-18} {entry.Network,-15} {entry.Amount,12:N2} {totalBonus,12:N2} {totalCredit,12:N2}");
}

Console.WriteLine("==========================================================================");
Console.WriteLine($"{"GRAND TOTAL",-34} {grandTotalAmount,12:N2} {grandTotalBonus,12:N2} {grandTotalCredit,12:N2}");
Console.WriteLine("==========================================================================");

public record TopUpEntry(string CustomerName, string Network, decimal Amount);
