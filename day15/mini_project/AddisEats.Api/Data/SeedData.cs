using Microsoft.AspNetCore.Identity;
using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class SeedData
{
    public static List<User> GetUsers()
    {
        var hasher = new PasswordHasher<User>();

        var almaz = new User
        {
            Id = 42,
            Phone = "0911223344",
            FullName = "Almaz Bekele",
            Role = "Customer",
            CreatedAtUtc = DateTime.UtcNow
        };
        almaz.PasswordHash = hasher.HashPassword(almaz, "Password123!");

        var dawitCustomer = new User
        {
            Id = 45,
            Phone = "0911556677",
            FullName = "Dawit Customer",
            Role = "Customer",
            CreatedAtUtc = DateTime.UtcNow
        };
        dawitCustomer.PasswordHash = hasher.HashPassword(dawitCustomer, "Password123!");

        var restaurant = new User
        {
            Id = 43,
            Phone = "0911334455",
            FullName = "Yod Abyssinia Manager",
            Role = "Restaurant",
            RestaurantId = 1,
            IsVerified = true,
            CreatedAtUtc = DateTime.UtcNow
        };
        restaurant.PasswordHash = hasher.HashPassword(restaurant, "Password123!");

        var courier = new User
        {
            Id = 44,
            Phone = "0911445566",
            FullName = "Dawit Courier",
            Role = "Courier",
            CreatedAtUtc = DateTime.UtcNow
        };
        courier.PasswordHash = hasher.HashPassword(courier, "Password123!");

        return new List<User> { almaz, dawitCustomer, restaurant, courier };
    }

    public static List<Restaurant> GetRestaurants()
    {
        var restaurants = new List<Restaurant>
        {
            new() { Id = 1, Name = "Yod Abyssinia", Area = "Bole", DeliveryFeeEtb = 50.00m, OwnerPhone = "0911223344", CommissionRate = 0.15m },
            new() { Id = 2, Name = "Kategna Lounge", Area = "Bole", DeliveryFeeEtb = 55.00m, OwnerPhone = "0911334455", CommissionRate = 0.15m },
            new() { Id = 3, Name = "2000 Habesha", Area = "Bole", DeliveryFeeEtb = 45.00m, OwnerPhone = "0911445566", CommissionRate = 0.12m },
            new() { Id = 4, Name = "Bole Rock", Area = "Bole", DeliveryFeeEtb = 60.00m, OwnerPhone = "0911556677", CommissionRate = 0.14m },
            new() { Id = 5, Name = "Castelli Restaurant", Area = "Piassa", DeliveryFeeEtb = 70.00m, OwnerPhone = "0922112233", CommissionRate = 0.18m },
            new() { Id = 6, Name = "Taitu Hotel Dining", Area = "Piassa", DeliveryFeeEtb = 65.00m, OwnerPhone = "0922334455", CommissionRate = 0.15m },
            new() { Id = 7, Name = "Ristorante Italiano", Area = "Piassa", DeliveryFeeEtb = 60.00m, OwnerPhone = "0922556677", CommissionRate = 0.16m },
            new() { Id = 8, Name = "Dashen Traditional", Area = "Kazanchis", DeliveryFeeEtb = 55.00m, OwnerPhone = "0933112233", CommissionRate = 0.13m },
            new() { Id = 9, Name = "Antica Restaurant", Area = "Kazanchis", DeliveryFeeEtb = 50.00m, OwnerPhone = "0933445566", CommissionRate = 0.14m },
            new() { Id = 10, Name = "Kokeb Restaurant", Area = "Megenagna", DeliveryFeeEtb = 75.00m, OwnerPhone = "0944112233", CommissionRate = 0.12m },
            new() { Id = 11, Name = "Saba Lounge", Area = "Megenagna", DeliveryFeeEtb = 80.00m, OwnerPhone = "0944334455", CommissionRate = 0.15m },
            new() { Id = 12, Name = "Abyssinia Delight", Area = "Bole", DeliveryFeeEtb = 50.00m, OwnerPhone = "0955667788", CommissionRate = 0.15m }
        };

        int menuIdCounter = 1;
        for (int i = 0; i < 11; i++)
        {
            var r = restaurants[i];
            r.MenuItems = new List<MenuItem>
            {
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Special Doro Wat", Category = "Traditional", PriceEtb = 450.00m },
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Shiro Tegabino", Category = "Vegetarian", PriceEtb = 180.00m },
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Tibs Firfir", Category = "Meat", PriceEtb = 320.00m },
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Kitfo Special", Category = "Meat", PriceEtb = 420.00m },
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Yetsom Beyaynetu", Category = "Vegetarian", PriceEtb = 220.00m },
                new() { Id = menuIdCounter++, RestaurantId = r.Id, Name = "Jebena Coffee", Category = "Beverages", PriceEtb = 50.00m }
            };
        }

        return restaurants;
    }
}
