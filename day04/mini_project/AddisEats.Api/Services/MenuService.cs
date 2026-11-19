using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private readonly List<MenuItem> _items = new()
    {
        new(1, "Doro Wat", "Traditional", 450.00m),
        new(2, "Shiro Tegabino", "Vegetarian", 180.00m),
        new(3, "Special Beef Tibs", "Meat", 380.00m),
        new(4, "Kitfo Special", "Meat", 420.00m),
        new(5, "Yetsom Beyaynetu", "Vegetarian", 220.00m),
        new(6, "Jebena Buna", "Beverages", 50.00m)
    };

    public IReadOnlyList<MenuItem> GetAll(string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return _items.ToList();
        }

        return _items
            .Where(i => i.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public MenuItem? GetById(int id)
    {
        return _items.FirstOrDefault(i => i.Id == id);
    }

    public MenuItem Create(CreateMenuItemRequest request)
    {
        int newId = _items.Count > 0 ? _items.Max(i => i.Id) + 1 : 1;
        var created = new MenuItem(newId, request.Name, request.Category, request.PriceEtb);
        _items.Add(created);
        return created;
    }
}
