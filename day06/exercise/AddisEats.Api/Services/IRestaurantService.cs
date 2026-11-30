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
