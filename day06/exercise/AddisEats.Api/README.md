# Addis Eats Web API — Day 06 Capstone (Week 12 Routing & Controllers)

## Route Table

| Method | Path | Constraints | Query Parameters | Success Status | Failure Status |
|---|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | None | `area`, `areas` (repeated list), `maxFeeEtb`, `page`, `limit` | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/restaurants/{id:int}` | `:int` on `{id}` | None | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/restaurants/{id:int}/menu` | `:int` on `{id}` | `category` | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/orders/{id:int}` | `:int` on `{id}` | None | `200 OK` | `404 Not Found` |
| `POST` | `/api/v1/orders` | None | None | `201 Created` | `400 Bad Request` |
| `PATCH` | `/api/v1/orders/{id:int}/status` | `:int` on `{id}` | None | `200 OK` | `400 Bad Request`, `404 Not Found` |

## Self-Check Validation Checklist
- [x] Every ID route parameter constrained with `:int`.
- [x] `RestaurantQuery` bound with `[FromQuery]` carrying `Area`, `Areas`, `MaxFeeEtb`, `Page`, `Limit`.
- [x] `POST /api/v1/orders` returns `201 Created` with a `Location` header built via `CreatedAtAction(nameof(GetOne), ...)`.
- [x] `PATCH /api/v1/orders/{id:int}/status` transitions order status (`Placed`, `Preparing`, `OutForDelivery`, `Delivered`, `Cancelled`).
- [x] JSON serializer configured with `JsonNamingPolicy.CamelCase`, `JsonIgnoreCondition.WhenWritingNull`, and `JsonStringEnumConverter`.
- [x] `AddisEats.Api.http` includes test failing `:int` route constraint (`/restaurants/abc`).
