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

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (order is null)
        {
            return NotFound();
        }

        return Ok(order.ToDto());
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        if (req.RestaurantId <= 0 || req.Items == null || req.Items.Count == 0)
        {
            return BadRequest("Invalid order request.");
        }

        var order = _orderService.PlaceOrder(req);
        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, order.ToDto());
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        if (!Enum.TryParse<OrderStatus>(req.Status, true, out var parsedStatus))
        {
            return BadRequest($"Invalid status '{req.Status}'.");
        }

        bool updated = _orderService.UpdateStatus(id, parsedStatus);
        if (!updated)
        {
            return NotFound();
        }

        var order = _orderService.GetById(id);
        return Ok(order!.ToDto());
    }
}
