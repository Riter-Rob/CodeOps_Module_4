# Day 05 Exercises: Building the First API

## Exercise 2: Entity vs DTO Separation
- `Restaurant` (domain entity): Contains internal fields `OwnerPhone` and `CommissionRate`.
- `RestaurantDto` (HTTP contract): Exposes only public fields (`Id`, `Name`, `Area`, `DeliveryFeeEtb`).
- `ToDto()` extension method converts the entity to DTO, preventing sensitive operational and financial fields from leaking to clients.

## Exercise 5: Pagination Verification
At `limit=5`:
- Page 1 returns records 1 to 5.
- Page 2 returns records 6 to 10.
- Because `Search` sorts with `.OrderBy(r => r.Name)` before applying `.Skip((page - 1) * limit).Take(limit)`, page 2 contains zero duplicate records from page 1.

## Exercise 6: Two Empty Cases on Nested Menu Route
- `GET /api/v1/restaurants/9999/menu` returns `404 Not Found`: the parent restaurant resource does not exist.
- `GET /api/v1/restaurants/12/menu` returns `200 OK` with `[]`: the restaurant exists, but currently has no menu items cataloged.
- **One-line explanation:** 404 means the requested parent resource does not exist, whereas 200 with `[]` means the resource exists but holds an empty collection.

## Exercise 7: AddisEats.Api.http
Contains requests for:
1. `GET {{host}}/api/v1/restaurants`
2. `GET {{host}}/api/v1/restaurants?area=Bole&page=1&limit=5`
3. `GET {{host}}/api/v1/restaurants/1`
4. `GET {{host}}/api/v1/restaurants/9999` (verifying 404)

## Exercise 8: CORS Configuration
Configured in `Program.cs` before `MapControllers()`:
```csharp
builder.Services.AddCors(o => o.AddPolicy("frontend", p =>
    p.WithOrigins("http://localhost:5173")
     .AllowAnyHeader()
     .AllowAnyMethod()));

app.UseCors("frontend");
```
