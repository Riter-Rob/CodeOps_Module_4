using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

/// <summary>Endpoints for managing and placing food delivery orders.</summary>
[ApiController]
[Route("api/v1/[controller]")]
[Tags("Orders")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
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

    /// <summary>Retrieve an order by ID.</summary>
    /// <param name="id">Order unique identifier.</param>
    /// <response code="200">Returns order details.</response>
    /// <response code="404">If the order does not exist.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} does not exist.", "ORDER_NOT_FOUND");
        }

        return Ok(order.ToDto());
    }

    /// <summary>Place a new food delivery order.</summary>
    /// <param name="req">Order request with delivery details and item list.</param>
    /// <response code="201">Order successfully created and accepted.</response>
    /// <response code="400">If model validation fails (e.g., invalid phone format).</response>
    /// <response code="404">If the requested restaurant is not found.</response>
    /// <response code="409">If the restaurant is closed or unavailable.</response>
    /// <response code="422">If one or more menu items do not belong to the restaurant.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        var result = _orderService.PlaceOrder(req);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Business Rule Error", result.Error.Message, result.Error.Code);
        }

        var order = result.Value!;
        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    /// <summary>Update the lifecycle status of an existing order.</summary>
    /// <param name="id">Order unique identifier.</param>
    /// <param name="req">New status value (Placed, Preparing, OutForDelivery, Delivered, Cancelled).</param>
    /// <response code="200">Order status successfully updated.</response>
    /// <response code="400">If the provided status string is not a valid status.</response>
    /// <response code="404">If the order does not exist.</response>
    /// <response code="409">If the status transition is invalid (e.g., cancelling a delivered order).</response>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var parsedStatus))
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", $"Invalid status '{req.Status}'.", "VALIDATION_FAILED");
        }

        var result = _orderService.UpdateStatus(id, parsedStatus);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Status Conflict", result.Error.Message, result.Error.Code);
        }

        return Ok(result.Value!.ToDto());
    }

    /// <summary>Cancel an active order.</summary>
    /// <param name="id">Order unique identifier.</param>
    /// <response code="204">Order successfully cancelled.</response>
    /// <response code="404">If the order does not exist.</response>
    /// <response code="409">If the order is already delivered and cannot be cancelled.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Cancel(int id)
    {
        var result = _orderService.CancelOrder(id);
        if (!result.IsSuccess)
        {
            return ApiProblem(result.Error!.Status, "Operation Conflict", result.Error.Message, result.Error.Code);
        }

        return NoContent();
    }
}
