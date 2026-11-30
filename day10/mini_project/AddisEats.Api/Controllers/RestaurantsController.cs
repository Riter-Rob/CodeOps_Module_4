using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

/// <summary>Endpoints for browsing restaurants and menus.</summary>
[ApiController]
[Route("api/v1/[controller]")]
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

    /// <summary>Search and list active restaurants with optional filtering and pagination.</summary>
    /// <param name="query">Filter parameters including area, max delivery fee, and page limits.</param>
    /// <response code="200">Returns the filtered page of restaurants.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<RestaurantDto>), StatusCodes.Status200OK)]
    public ActionResult<List<RestaurantDto>> GetAll([FromQuery] RestaurantQuery query)
    {
        var results = _service.Search(query)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(results);
    }

    /// <summary>Retrieve a single restaurant by ID.</summary>
    /// <param name="id">Restaurant unique identifier.</param>
    /// <response code="200">Returns the requested restaurant details.</response>
    /// <response code="404">If no restaurant is found with the given ID.</response>
    [HttpGet("{id:int}")]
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

    /// <summary>Retrieve the menu for a specific restaurant.</summary>
    /// <param name="id">Restaurant unique identifier.</param>
    /// <param name="category">Optional category filter (e.g., Traditional, Vegetarian).</param>
    /// <response code="200">Returns list of available menu items.</response>
    /// <response code="404">If the restaurant does not exist.</response>
    [HttpGet("{id:int}/menu")]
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
}
