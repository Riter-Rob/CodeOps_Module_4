using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[Tags("Restaurants")]
[Produces("application/json")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;

    public RestaurantsController(IRestaurantService service)
    {
        _service = service;
    }

    private ObjectResult ApiProblem(int statusCode, string title, string detail, string code)
    {
        var pd = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };
        pd.Extensions["code"] = code;
        pd.Extensions["traceId"] = HttpContext.TraceIdentifier;
        return StatusCode(statusCode, pd);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<List<RestaurantDto>> GetAll([FromQuery] RestaurantQuery query)
    {
        var results = _service.Search(query)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(results);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Restaurant #{id} does not exist.", "RESTAURANT_NOT_FOUND");
        }

        return Ok(restaurant.ToDto());
    }

    [HttpGet("{id:int}/menu")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<List<MenuItemDto>> GetMenu(int id, [FromQuery] string? category)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Restaurant #{id} does not exist.", "RESTAURANT_NOT_FOUND");
        }

        var items = _service.GetMenuForRestaurant(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return Ok(items);
    }

    [HttpPost("{id:int}/menu")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<MenuItemDto> AddMenuItem(int id, [FromBody] MenuItemDto itemDto)
    {
        var restaurant = _service.GetById(id);
        if (restaurant is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Restaurant #{id} does not exist.", "RESTAURANT_NOT_FOUND");
        }

        var item = new MenuItem
        {
            Id = restaurant.MenuItems.Count > 0 ? restaurant.MenuItems.Max(m => m.Id) + 1 : 1,
            RestaurantId = id,
            Name = itemDto.Name,
            Category = itemDto.Category,
            PriceEtb = itemDto.PriceEtb
        };

        restaurant.MenuItems.Add(item);
        return StatusCode(StatusCodes.Status201Created, item.ToDto());
    }
}
