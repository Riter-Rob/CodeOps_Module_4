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

        _logger.LogInformation("Searching restaurants with Area: {Area}, MaxFee: {MaxFeeEtb}, Page: {Page}, Limit: {Limit}",
            query.Area ?? "All", query.MaxFeeEtb, safePage, safeLimit);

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

    public Restaurant? GetById(int id)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == id && r.IsActive);
        if (restaurant is null)
        {
            _logger.LogWarning("Restaurant {RestaurantId} not found", id);
        }
        else
        {
            _logger.LogDebug("Retrieved restaurant {RestaurantId} ({RestaurantName})", id, restaurant.Name);
        }
        return restaurant;
    }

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
        if (restaurant is null)
        {
            return new List<MenuItem>();
        }

        return restaurant.MenuItems
            .Where(m => string.IsNullOrWhiteSpace(category) || m.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
