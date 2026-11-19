using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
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
        return StatusCode(statusCode, pd);
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order with ID {id} was not found.", "ORDER_NOT_FOUND");
        }

        return Ok(order.ToDto());
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        if (req.RestaurantId <= 0 || req.Items == null || req.Items.Count == 0)
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", "Invalid order parameters.", "VALIDATION_FAILED");
        }

        var order = _orderService.PlaceOrder(req);
        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var existing = _orderService.GetById(id);
        if (existing is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order with ID {id} was not found.", "ORDER_NOT_FOUND");
        }

        if (existing.Status == OrderStatus.Delivered && req.Status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            return ApiProblem(StatusCodes.Status409Conflict, "Conflict", "Delivered orders cannot be cancelled.", "ORDER_ALREADY_DELIVERED");
        }

        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var parsedStatus))
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", $"Invalid status '{req.Status}'.", "VALIDATION_FAILED");
        }

        _orderService.UpdateStatus(id, parsedStatus);
        return Ok(existing.ToDto());
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        var existing = _orderService.GetById(id);
        if (existing is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order with ID {id} was not found.", "ORDER_NOT_FOUND");
        }

        if (existing.Status == OrderStatus.Delivered)
        {
            return ApiProblem(StatusCodes.Status409Conflict, "Conflict", "Delivered orders cannot be cancelled.", "ORDER_ALREADY_DELIVERED");
        }

        _orderService.CancelOrder(id);
        return NoContent();
    }
}
