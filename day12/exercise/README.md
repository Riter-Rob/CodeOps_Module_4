# Day 12 Exercises: Authorization & Protected Routes

## Exercise 1: Permission Matrix
| Operation | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| Browse restaurants and menus | Yes | Yes | Yes | Yes |
| Place an order | No | Yes | No | No |
| Read an order | No | Own only | Own restaurant | Assigned only |
| Cancel an order | No | Own only | Own restaurant | No |
| Update order status | No | No | Own restaurant | Assigned only |
| Create or edit a menu item | No | No | Own restaurant (Verified) | No |

## Exercise 2 & 3: Global Protection & FallbackPolicy
- Applied `[Authorize]` at controller level across all controllers.
- Marked public endpoints (`GET /api/v1/restaurants`, `/menu`) with `[AllowAnonymous]`.
- Registered `FallbackPolicy` requiring `RequireAuthenticatedUser()`.
- **Finding:** Requests without an `Authorization` header to non-anonymous endpoints are rejected with `401 Unauthorized` before reaching controller actions.

## Exercise 4: Role-Based Protection vs 403
- Protected menu modification (`POST /api/v1/restaurants/{id}/menu`) with `[Authorize(Policy = "VerifiedRestaurant")]`.
- **Test:** A request with a Courier token (`Dawit Courier`) was sent to add a menu item.
- **Result:** Returned `403 Forbidden` (not `401 Unauthorized`), confirming that the caller is authenticated but lacks required permissions.

## Exercise 5 & 6: Resource-Based Authorization (BOLA Prevention)
- Implemented `OrderCustomerHandler`, `OrderRestaurantHandler`, and `OrderCourierHandler` with `IAuthorizationService`.
- **Cross-Account Test:**
  - Order #101 was placed by Almaz (`UserId = 42`).
  - Almaz called `GET /api/v1/orders/101` with her Bearer token -> Received `200 OK`.
  - Dawit (`UserId = 45`) called `GET /api/v1/orders/101` with his Bearer token -> Received `403 Forbidden`.
  - Restaurant Manager (`RestaurantId = 1`) called `GET /api/v1/orders/101` -> Received `200 OK`.
- BOLA (Broken Object Level Authorization) is prevented because authorization is evaluated against the loaded `Order` resource.

## Exercise 7: Policy Chaining Role and Claim
```csharp
options.AddPolicy("VerifiedRestaurant", policy =>
    policy.RequireRole("Restaurant")
          .RequireClaim("verified", "true"));
```
- **One-line explanation:** An `[Authorize(Roles = ...)]` attribute can only evaluate role membership with OR conjunction, whereas a policy allows combining both role and custom claims using AND conjunction.

## Exercise 8: ProducesResponseType Coverage
- Added `[ProducesResponseType(StatusCodes.Status401Unauthorized)]` and `[ProducesResponseType(StatusCodes.Status403Forbidden)]` to protected controller endpoints.
- Both status codes are visible in the Swagger UI and OpenAPI documentation schema.
