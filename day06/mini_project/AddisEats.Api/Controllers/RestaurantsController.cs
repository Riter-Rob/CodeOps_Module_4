using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;

    public RestaurantsController(IRestaurantService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<object> GetAll([FromQuery] RestaurantQuery query)
    {
        var results = _service.Search(query)
            .Select(r => r.ToDto())
            .ToList();

        int total = _service.CountAll(query);

        return Ok(new
        {
            data = results,
            page = Math.Max(1, query.Page),
            pageSize = Math.Max(1, query.Limit),
            total
        });
    }

    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        return Ok(restaurant.ToDto());
    }

    [HttpGet("{id:int}/menu")]
    public ActionResult<List<MenuItemDto>> GetMenu(int id, [FromQuery] string? category)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        var items = _service.GetMenuForRestaurant(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return Ok(items);
    }
}
