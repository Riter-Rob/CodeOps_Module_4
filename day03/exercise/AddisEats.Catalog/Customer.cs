namespace AddisEats.Catalog;

public record Customer(string Name, string PhoneNumber);

public class CustomerClass
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }

    public CustomerClass(string name, string phoneNumber)
    {
        Name = name;
        PhoneNumber = phoneNumber;
    }
}
