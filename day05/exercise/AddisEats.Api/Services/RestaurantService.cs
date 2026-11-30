using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _restaurants = SeedData.GetRestaurants();

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        int safePage = Math.Max(1, page);
        int safeLimit = Math.Max(1, limit);

        return _restaurants
            .Where(r => r.IsActive)
            .Where(r => string.IsNullOrWhiteSpace(area) || r.Area.Equals(area, StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Name)
            .Skip((safePage - 1) * safeLimit)
            .Take(safeLimit)
            .ToList();
    }

    public Restaurant? GetById(int id)
    {
        return _restaurants.FirstOrDefault(r => r.Id == id && r.IsActive);
    }

    public int CountAll(string? area)
    {
        return _restaurants
            .Where(r => r.IsActive)
            .Count(r => string.IsNullOrWhiteSpace(area) || r.Area.Equals(area, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<MenuItem> GetMenuForRestaurant(int restaurantId, string? category)
    {
        var restaurant = GetById(restaurantId);
        if (restaurant is null) return new List<MenuItem>();

        return restaurant.MenuItems
            .Where(m => string.IsNullOrWhiteSpace(category) || m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
