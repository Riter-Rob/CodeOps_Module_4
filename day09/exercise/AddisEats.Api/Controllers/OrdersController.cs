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
        pd.Extensions["traceId"] = HttpContext.TraceIdentifier;
        return StatusCode(statusCode, pd);
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} does not exist.", "ORDER_NOT_FOUND");
        }

        return Ok(order.ToDto());
    }

    [HttpPost]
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

    [HttpPatch("{id:int}/status")]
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

    [HttpDelete("{id:int}")]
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
