using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services;
using AddisEats.Api.Storage;
using AddisEats.Api.Validation;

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
    private readonly IFileStorage _fileStorage;
    private readonly INotificationDispatcher _notificationDispatcher;
    private readonly IOrderNotifier _orderNotifier;
    private readonly IComplaintService _complaintService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderService orderService,
        IAuthorizationService authorizationService,
        IFileStorage fileStorage,
        INotificationDispatcher notificationDispatcher,
        IOrderNotifier orderNotifier,
        IComplaintService complaintService,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
        _fileStorage = fileStorage;
        _notificationDispatcher = notificationDispatcher;
        _orderNotifier = orderNotifier;
        _complaintService = complaintService;
        _logger = logger;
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
        _ = _notificationDispatcher.DispatchOrderPlacedAsync(order, "orders@addiseats.et", CancellationToken.None);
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

        _ = _notificationDispatcher.DispatchStatusUpdateAsync(order, parsedStatus, CancellationToken.None);
        _ = _orderNotifier.StatusChangedAsync(order.Id, parsedStatus, order.Version, CancellationToken.None);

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

    [HttpPost("{id:int}/confirmation-photo")]
    [Authorize(Roles = "Courier,Restaurant")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadConfirmationPhoto(int id, IFormFile? file, CancellationToken ct)
    {
        if (file is null)
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", "The file part is required.", "FILE_REQUIRED");
        }

        var order = _orderService.GetById(id);
        if (order is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Order #{id} not found.", "ORDER_NOT_FOUND");
        }

        var validationResult = await FileSignatureValidator.ValidateImageAsync(file, ct);
        if (!validationResult.IsSuccess)
        {
            return ApiProblem(validationResult.Error!.Status, "Validation Error", validationResult.Error.Message, validationResult.Error.Code);
        }

        if (!string.IsNullOrEmpty(order.ConfirmationPhotoStoredName))
        {
            await _fileStorage.DeleteAsync(order.ConfirmationPhotoStoredName, ct);
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var storedName = $"{Guid.NewGuid():N}{ext}";

        await using var stream = file.OpenReadStream();
        await _fileStorage.SaveAsync(stream, storedName, ct);

        order.ConfirmationPhotoStoredName = storedName;
        order.ConfirmationPhotoOriginalName = Path.GetFileName(file.FileName);
        order.ConfirmationPhotoContentType = ext == ".png" ? "image/png" : (ext == ".webp" ? "image/webp" : "image/jpeg");

        _logger.LogInformation("Order {OrderId} delivery confirmation photo uploaded as {StoredName}", id, storedName);

        var locationUrl = Url.Action(nameof(GetConfirmationPhoto), new { id }) ?? $"/api/v1/orders/{id}/confirmation-photo";
        return Created(locationUrl, new
        {
            orderId = id,
            originalName = order.ConfirmationPhotoOriginalName,
            url = locationUrl
        });
    }

    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfirmationPhoto(int id, CancellationToken ct)
    {
        var order = _orderService.GetById(id);
        if (order?.ConfirmationPhotoStoredName is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", "No confirmation photo exists for this order.", "PHOTO_NOT_FOUND");
        }

        var authResult = await _authorizationService.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        var stream = await _fileStorage.OpenAsync(order.ConfirmationPhotoStoredName, ct);
        if (stream is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", "Confirmation photo file missing.", "PHOTO_FILE_MISSING");
        }

        Response.Headers.CacheControl = "private, no-store";
        return File(stream, order.ConfirmationPhotoContentType ?? "image/jpeg");
    }

    [HttpPost("{id:int}/complaints")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComplaintDto>> CreateComplaint(int id, [FromBody] CreateComplaintRequest req)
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

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0";
        int.TryParse(userIdStr, out int customerId);

        var complaint = _complaintService.CreateComplaint(id, customerId, req.Text);
        _ = _complaintService.ClassifyAndUpdateAsync(complaint.Id, CancellationToken.None);

        return CreatedAtAction(nameof(GetComplaint), new { id, complaintId = complaint.Id }, complaint.ToDto());
    }

    [HttpGet("{id:int}/complaints/{complaintId:int}")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComplaintDto>> GetComplaint(int id, int complaintId)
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

        var complaint = _complaintService.GetById(complaintId);
        if (complaint is null || complaint.OrderId != id)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Complaint #{complaintId} not found.", "COMPLAINT_NOT_FOUND");
        }

        return Ok(complaint.ToDto());
    }
}
