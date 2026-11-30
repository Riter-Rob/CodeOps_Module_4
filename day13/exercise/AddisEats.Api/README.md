# AddisEats Delivery API (Day 12 - Authorization & Protected Routes)

RESTful food delivery API implementing role-based, policy-based, and resource-based authorization.

## Permission Matrix

| Operation | Anonymous | Customer | Restaurant | Courier | Enforced By |
|---|---|---|---|---|---|
| Browse restaurants & menus | Yes | Yes | Yes | Yes | `[AllowAnonymous]` |
| Place an order | No | Yes | No | No | `[Authorize(Roles = "Customer")]` |
| Read an order | No | Own only | Own restaurant | Assigned only | `OrderCustomerHandler`, `OrderRestaurantHandler`, `OrderCourierHandler` |
| Cancel an order | No | Own only | Own restaurant | No | `OrderOperations.Cancel` resource check |
| Update order status | No | No | Own restaurant | Assigned only | `OrderOperations.UpdateStatus` resource check |
| Create or edit menu item | No | No | Own restaurant (Verified) | No | `[Authorize(Policy = "VerifiedRestaurant")]` |

## 401 Unauthorized vs 403 Forbidden

- **401 Unauthorized:** Decided by authentication middleware when no token is supplied, or when the token is invalid/expired. The client should refresh the token or re-authenticate.
- **403 Forbidden:** Decided by authorization handlers or policy checks when the caller's identity is verified, but they do not possess the required permissions or do not own the requested resource (e.g., Customer A attempting to read Customer B's order). The client must not retry blindly.

## FallbackPolicy Protection

Configured globally in `Program.cs`:
```csharp
options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();
```
Every endpoint in the application requires a valid authenticated user by default unless explicitly decorated with `[AllowAnonymous]`.

## VerifiedRestaurant Policy

Chains a role requirement and a claim check:
```csharp
options.AddPolicy("VerifiedRestaurant", policy =>
    policy.RequireRole("Restaurant")
          .RequireClaim("verified", "true"));
```
This ensures unverified restaurants or other roles cannot modify menu items.
