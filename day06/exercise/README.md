# Day 06 Exercises: Routing & Controllers

## Exercise 1: Route Constraints vs Bad Request
Adding the `:int` route constraint:
- `/api/v1/restaurants/abc` now returns `404 Not Found` (instead of 400), because the router does not match the URL to the action template at all.

## Exercise 2: Silent-Default Failure on Route Parameter Name Mismatch
- If the route attribute is `[HttpGet("{id:int}")]` but the method parameter is named `int restaurantId`, the parameter does not match the route token and receives its default value `0`.
- **One-line explanation:** It is not a compile error because ASP.NET Core matches route values to parameter names by convention at runtime, falling back to type defaults when unmatched.

## Exercise 4: Multi-Value Query String Binding (`Areas`)
- Request: `?areas=Bole&areas=Piassa` binds to `List<string> Areas` containing `["Bole", "Piassa"]`.
- When no `areas` query parameter is supplied, `Areas.Count == 0`, returning all restaurants rather than an empty list.

## Exercise 5: Route Collision and Ambiguity Exception
Creating conflicting routes:
```csharp
[HttpGet("{id}")]
public IActionResult GetOne(int id) { ... }

[HttpGet("{slug}")]
public IActionResult GetBySlug(string slug) { ... }
```
Produces startup exception:
```text
Microsoft.AspNetCore.Routing.Matching.AmbiguousMatchException: The request matched multiple endpoints. Matches:
AddisEats.Api.Controllers.RestaurantsController.GetOne
AddisEats.Api.Controllers.RestaurantsController.GetBySlug
```
**Two Fixes:**
1. **Route Constraint:** `[HttpGet("{id:int}")]` and `[HttpGet("{slug:alpha}")]`.
2. **Distinct Literal Segment:** `[HttpGet("{id:int}")]` and `[HttpGet("by-slug/{slug}")]`.

## Exercise 6: `ActionResult<T>` in Swagger
- Returning `ActionResult<RestaurantDto>` allows Swashbuckle / Swagger to infer the schema of `RestaurantDto` automatically for 200 responses, eliminating empty response examples.

## Exercise 8: JSON Serialization Settings
Configured in `Program.cs`:
```csharp
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
```
Enums serialize as `"Placed"` instead of `0`, and null properties are omitted from payloads.
