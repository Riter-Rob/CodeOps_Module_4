using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(RestaurantQuery query);
    Restaurant? GetById(int id);
    int CountAll(RestaurantQuery query);
    IReadOnlyList<MenuItem> GetMenuForRestaurant(int restaurantId, string? category);
    MenuItem? GetMenuItem(int restaurantId, int menuItemId);
    MenuItem? FindMenuItem(int menuItemId);
    IReadOnlyList<string> GetReferencedPhotoNames();
}

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _restaurants = SeedData.GetRestaurants();
    private readonly ILogger<RestaurantService> _logger;

    public RestaurantService(ILogger<RestaurantService> logger)
    {
        _logger = logger;
    }

    public IReadOnlyList<Restaurant> Search(RestaurantQuery query)
    {
        int safePage = Math.Max(1, query.Page);
        int safeLimit = Math.Clamp(query.Limit, 1, 50);

        _logger.LogInformation("Searching restaurants: Area {Area}, Limit {Limit}", query.Area ?? "All", safeLimit);

        return _restaurants
            .Where(r => r.IsActive)
            .Where(r => string.IsNullOrWhiteSpace(query.Area) || r.Area.Equals(query.Area, StringComparison.OrdinalIgnoreCase))
            .Where(r => query.Areas.Count == 0 || query.Areas.Any(a => a.Equals(r.Area, StringComparison.OrdinalIgnoreCase)))
            .Where(r => query.MaxFeeEtb == null || r.DeliveryFeeEtb <= query.MaxFeeEtb.Value)
            .OrderBy(r => r.Name)
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .ToList();
    }

    public Restaurant? GetById(int id) => _restaurants.FirstOrDefault(r => r.Id == id && r.IsActive);

    public int CountAll(RestaurantQuery query)
    {
        return _restaurants
            .Where(r => r.IsActive)
            .Where(r => string.IsNullOrWhiteSpace(query.Area) || r.Area.Equals(query.Area, StringComparison.OrdinalIgnoreCase))
            .Where(r => query.Areas.Count == 0 || query.Areas.Any(a => a.Equals(r.Area, StringComparison.OrdinalIgnoreCase)))
            .Count(r => query.MaxFeeEtb == null || r.DeliveryFeeEtb <= query.MaxFeeEtb.Value);
    }

    public IReadOnlyList<MenuItem> GetMenuForRestaurant(int restaurantId, string? category)
    {
        var restaurant = GetById(restaurantId);
        if (restaurant is null) return new List<MenuItem>();

        return restaurant.MenuItems
            .Where(m => string.IsNullOrWhiteSpace(category) || m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public MenuItem? GetMenuItem(int restaurantId, int menuItemId)
    {
        var restaurant = GetById(restaurantId);
        return restaurant?.MenuItems.FirstOrDefault(m => m.Id == menuItemId);
    }

    public MenuItem? FindMenuItem(int menuItemId)
    {
        foreach (var r in _restaurants)
        {
            var item = r.MenuItems.FirstOrDefault(m => m.Id == menuItemId);
            if (item != null) return item;
        }
        return null;
    }

    public IReadOnlyList<string> GetReferencedPhotoNames()
    {
        return _restaurants
            .SelectMany(r => r.MenuItems)
            .Where(m => !string.IsNullOrEmpty(m.PhotoStoredName))
            .Select(m => m.PhotoStoredName!)
            .ToList();
    }
}
