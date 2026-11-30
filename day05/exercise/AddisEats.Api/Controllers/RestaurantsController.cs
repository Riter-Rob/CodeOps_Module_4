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
    public IActionResult GetAll([FromQuery] string? area, [FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var results = _service.Search(area, page, limit)
            .Select(r => r.ToDto())
            .ToList();

        int total = _service.CountAll(area);

        return Ok(new
        {
            data = results,
            page = Math.Max(1, page),
            pageSize = Math.Max(1, limit),
            total
        });
    }

    [HttpGet("{id}")]
    public IActionResult GetOne(int id)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return NotFound();
        }

        return Ok(restaurant.ToDto());
    }

    [HttpGet("{id}/menu")]
    public IActionResult GetMenu(int id, [FromQuery] string? category)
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
