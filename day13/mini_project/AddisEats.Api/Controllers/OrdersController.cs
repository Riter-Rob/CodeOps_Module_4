using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
[EnableRateLimiting("orders")]
[Tags("Orders")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrdersController(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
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

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} does not exist.", "ORDER_NOT_FOUND");
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        return Ok(order.ToDto());
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0";
        int.TryParse(userIdStr, out int customerId);

        var result = _orderService.PlaceOrder(req, customerId);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Business Rule Error", result.Error.Message, result.Error.Code);
        }

        var order = result.Value!;
        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var parsedStatus))
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", $"Invalid status '{req.Status}'.", "VALIDATION_FAILED");
        }

        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} does not exist.", "ORDER_NOT_FOUND");
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.UpdateStatus);
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        var result = _orderService.UpdateStatus(id, parsedStatus);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Status Conflict", result.Error.Message, result.Error.Code);
        }

        return Ok(result.Value!.ToDto());
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} does not exist.", "ORDER_NOT_FOUND");
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.Cancel);
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        var result = _orderService.CancelOrder(id);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Operation Conflict", result.Error.Message, result.Error.Code);
        }

        return NoContent();
    }
}
