using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Services;
using AddisEats.Api.Storage;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/menu-items")]
[Tags("Menu Items")]
public class MenuItemsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;
    private readonly IFileStorage _fileStorage;
    private readonly ILogger<MenuItemsController> _logger;

    public MenuItemsController(IRestaurantService restaurantService, IFileStorage fileStorage, ILogger<MenuItemsController> logger)
    {
        _restaurantService = restaurantService;
        _fileStorage = fileStorage;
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

    [HttpPost("{id:int}/photo")]
    [Authorize(Policy = "VerifiedRestaurant")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    [Produces("application/json")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadPhoto(int id, IFormFile? file, [FromForm] string? caption, CancellationToken ct)
    {
        if (file is null)
        {
            return ApiProblem(StatusCodes.Status400BadRequest, "Validation Error", "The file part is required.", "FILE_REQUIRED");
        }

        var menuItem = _restaurantService.FindMenuItem(id);
        if (menuItem is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", $"Menu item #{id} not found.", "MENU_ITEM_NOT_FOUND");
        }

        var validationResult = await FileSignatureValidator.ValidateImageAsync(file, ct);
        if (!validationResult.IsSuccess)
        {
            return ApiProblem(validationResult.Error!.Status, "File Validation Error", validationResult.Error.Message, validationResult.Error.Code);
        }

        // Replacement cleanup: delete previously stored photo if present
        if (!string.IsNullOrEmpty(menuItem.PhotoStoredName))
        {
            await _fileStorage.DeleteAsync(menuItem.PhotoStoredName, ct);
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var storedName = $"{Guid.NewGuid():N}{ext}";

        await using var stream = file.OpenReadStream();
        await _fileStorage.SaveAsync(stream, storedName, ct);

        menuItem.PhotoStoredName = storedName;
        menuItem.PhotoOriginalName = Path.GetFileName(file.FileName);
        menuItem.PhotoContentType = ext == ".png" ? "image/png" : (ext == ".webp" ? "image/webp" : "image/jpeg");

        _logger.LogInformation("Menu item {MenuItemId} photo uploaded as {StoredName}", id, storedName);

        var locationUrl = Url.Action(nameof(GetPhoto), new { id }) ?? $"/api/v1/menu-items/{id}/photo";
        return Created(locationUrl, new
        {
            menuItemId = id,
            originalName = menuItem.PhotoOriginalName,
            url = locationUrl,
            caption
        });
    }

    [HttpGet("{id:int}/photo")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
    {
        var menuItem = _restaurantService.FindMenuItem(id);
        if (menuItem?.PhotoStoredName is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", "No photo exists for this menu item.", "PHOTO_NOT_FOUND");
        }

        var stream = await _fileStorage.OpenAsync(menuItem.PhotoStoredName, ct);
        if (stream is null)
        {
            return ApiProblem(StatusCodes.Status404NotFound, "Not Found", "Photo file could not be found.", "PHOTO_FILE_MISSING");
        }

        // Public menu photo: cacheable for 7 days
        Response.Headers.CacheControl = "public, max-age=604800";
        return File(stream, menuItem.PhotoContentType ?? "image/jpeg");
    }
}
