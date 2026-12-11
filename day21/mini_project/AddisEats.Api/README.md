# Addis Eats API

Addis Eats API is an ASP.NET Core 8 backend for local food delivery across Addis Ababa neighborhoods. It supports browsing restaurants and menus, JWT authentication with rotating refresh tokens, resource-authorized ordering, multipart photo uploads, real-time SignalR status tracking, and asynchronous notifications/complaint classification. Every external dependency sits behind an interface so core order placement keeps working even when downstream services are degraded.

## Running it

Prerequisites: .NET 8 SDK (`8.0+`). No secrets are stored in the repository; the application uses `ValidateOnStart()` and refuses to boot unless `Jwt:SigningKey` (minimum 32 characters) is supplied.

Set the development secret and launch in one flow:
```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "your-random-signing-key-at-least-32-characters-long"
dotnet run --urls http://localhost:5299
```
Or pass via environment variable:
```bash
Jwt__SigningKey="your-random-signing-key-at-least-32-characters-long" dotnet run --urls http://localhost:5299
```

## Architecture

- **Controllers (`Controllers/`):** Thin HTTP endpoints handling routing, model validation, `ProducesResponseType`, and `IAuthorizationService` checks.
- **Authorization (`Authorization/`):** Role, claim (`VerifiedRestaurant`), and resource handlers (`OrderCustomerHandler`, `OrderRestaurantHandler`, `OrderCourierHandler`) preventing BOLA/IDOR.
- **Services (`Services/`):** Domain operations (`RestaurantService`, `OrderService`, `AuthService`, `ComplaintService`) returning `Result<T>` without HTTP coupling.
- **Boundary Interfaces (`Storage/`, `Notifications/`, `Ai/`):** `IFileStorage`, `IEmailSender`, `INotificationChannel`, and `IAiClient` isolate disk, email, SMS, and LLM calls.
- **Background Workers (`Jobs/`):** Bounded `Channel<IBackgroundJob>` queue drained by `NotificationWorker` (`IServiceScopeFactory` per job) plus hourly `OrphanedFileSweeper` and 21:00 Addis `DailyDigestWorker`.

## Route table

| Method / Transport | Path | Auth | Success | Failures |
|---|---|---|---|---|
| `GET` | `/api/v1/health/live` | `[AllowAnonymous]` | `200` | — |
| `GET` | `/api/v1/health/ready` | `[AllowAnonymous]` | `200` | `503` |
| `GET` | `/api/v1/health` | `[AllowAnonymous]` | `200` | — |
| `POST` | `/api/v1/auth/register` | `[AllowAnonymous]` | `201` | `400`, `409`, `429` |
| `POST` | `/api/v1/auth/login` | `[AllowAnonymous]` | `200` | `401`, `429` |
| `POST` | `/api/v1/auth/refresh` | `[AllowAnonymous]` | `200` | `401` |
| `POST` | `/api/v1/auth/logout` | `[AllowAnonymous]` | `204` | — |
| `GET` | `/api/v1/restaurants` | `[AllowAnonymous]` | `200` | — |
| `GET` | `/api/v1/restaurants/{id:int}` | `[AllowAnonymous]` | `200` | `404` |
| `GET` | `/api/v1/restaurants/{id:int}/menu` | `[AllowAnonymous]` | `200` | `404` |
| `POST` | `/api/v1/restaurants/{id:int}/menu` | `VerifiedRestaurant` | `201` | `401`, `403`, `404` |
| `POST` | `/api/v1/menu-items/{id:int}/photo` | `VerifiedRestaurant` | `201` | `400`, `401`, `403`, `404` |
| `GET` | `/api/v1/menu-items/{id:int}/photo` | `[AllowAnonymous]` | `200` | `404` |
| `POST` | `/api/v1/orders` | `Customer` | `201` | `400`, `401`, `403`, `404`, `409`, `422`, `429` |
| `GET` | `/api/v1/orders/{id:int}` | Resource (`Read`) | `200` | `401`, `403`, `404` |
| `PATCH` | `/api/v1/orders/{id:int}/status` | Resource (`UpdateStatus`) | `200` | `400`, `401`, `403`, `404`, `409` |
| `DELETE` | `/api/v1/orders/{id:int}` | Resource (`Cancel`) | `204` | `401`, `403`, `404`, `409` |
| `POST` | `/api/v1/orders/{id:int}/confirmation-photo` | `Courier,Restaurant` | `201` | `400`, `401`, `403`, `404` |
| `GET` | `/api/v1/orders/{id:int}/confirmation-photo` | Resource (`Read`) | `200` | `401`, `403`, `404` |
| `POST` | `/api/v1/orders/{id:int}/complaints` | `Customer` + `Read` | `201` | `400`, `401`, `403`, `404` |
| `GET` | `/api/v1/orders/{id:int}/complaints/{complaintId:int}` | Resource (`Read`) | `200` | `401`, `403`, `404` |
| SignalR | `/hubs/orders` (`Watch`) | JWT + `OrderOperations.Read` | Group join | `HubException` |

## Error catalogue

| Code | Status | Meaning | How Client Reacts |
|---|---|---|---|
| `VALIDATION_FAILED` | `400` | Invalid request fields or format | Display field-level errors from `errors` |
| `FILE_EMPTY` / `FILE_TOO_LARGE` | `400` | Missing bytes or exceeds 5 MB | Prompt user for valid <= 5 MB image |
| `FILE_TYPE_NOT_ALLOWED` / `INVALID_SIGNATURE` | `400` | Disallowed extension or magic byte mismatch | Reject non-JPEG/PNG/WebP upload |
| `INVALID_CREDENTIALS` / `TOKEN_COMPROMISED` | `401` | Bad login or reused revoked refresh token | Re-authenticate user |
| `RESTAURANT_NOT_FOUND` / `ORDER_NOT_FOUND` | `404` | Target resource ID does not exist | Show not found view |
| `PHONE_EXISTS` / `ORDER_ALREADY_DELIVERED` | `409` | Duplicate registration or invalid transition | Refresh UI state |
| `MENU_ITEM_NOT_FOUND` | `422` | Menu item does not belong to restaurant | Reload restaurant menu |
| `AI_UNPARSEABLE` / `AI_TIMEOUT` | `502 / 504` | AI output invalid or timed out | Internal fallback routes complaint to `Other` |

## Permission matrix

| Operation | Anonymous | Customer | Restaurant | Courier |
|---|---|---|---|---|
| Browse restaurants & menus | Yes | Yes | Yes | Yes |
| Place an order | No | Yes | No | No |
| Read an order / confirmation photo | No | Own only | Own restaurant | Assigned only |
| Cancel an order | No | Own only | Own restaurant | No |
| Update order status | No | No | Own restaurant | Assigned only |
| Create menu item / upload menu photo | No | No | Own restaurant (Verified) | No |

## Notification matrix

| Event | Customer | Restaurant | Courier |
|---|---|---|---|
| `OrderPlaced` | Email + SMS | Email | — |
| `OrderAccepted` / `OutForDelivery` | SMS | — | — |
| `CourierAssigned` | SMS | — | SMS |
| `Delivered` | Email | Email (21:00 daily digest) | — |
| `OrderCancelled` | Email | Email | SMS if assigned |

## Job map

| Work | Queue | If It Is Lost |
|---|---|---|
| Order confirmation email & SMS | `JobQueue` (bounded `Channel<T>`) | Customer is not told |
| Restaurant new-order alert | `JobQueue` (bounded `Channel<T>`) | Food is not started |
| Live status push | Direct SignalR push | Screen updates late |
| Complaint classification | `JobQueue` (in-memory) | Routed to default `Other` queue |
| Orphaned file sweep | `OrphanedFileSweeper` (hourly) | Disk grows slightly |
| Restaurant daily digest | `DailyDigestWorker` (21:00 EAT) | One digest is missed |

## Degradation

| Unavailable | Ordering | What the Customer Sees |
|---|---|---|
| Nothing | Works | Everything works normally |
| Mail server | Works | No email; SMS arrives |
| SMS provider | Works | No SMS; email arrives |
| AI provider (`Ai:Enabled=false`) | Works | Complaints route silently to `Other` queue |
| File storage | Works | Photo upload fails cleanly; ordering unaffected |
| SignalR hub | Works | Status updates still arrive via SMS / HTTP |
| Data store | Down | `/api/v1/health/ready` returns `503 Service Unavailable` |

## Logging policy

- Uses semantic structured message templates (`Order {OrderId} placed for {TotalEtb} ETB in {Area}`); no string interpolation in logs.
- Phone numbers are masked (`091***44`), street addresses and tokens/passwords/prompts are never logged.
- `CorrelationIdMiddleware` attaches `X-Correlation-Id` and `Path` to the ambient log scope.
- `Microsoft.*` framework logs are suppressed to `Warning`; `AddisEats` runs at `Debug` in development.

## Testing

Regenerate OpenAPI spec and run the Newman regression suite:
```bash
newman run tests/AddisEats.postman_collection.json \
  --environment tests/local.postman_environment.json \
  --env-var "customerPassword=Password123!" \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export docs/api-tests.html
```
See [docs/api-tests.html](docs/api-tests.html) and [docs/AUDIT.md](docs/AUDIT.md).

## Known limitations

- Uses in-memory collections for restaurants, users, orders, and complaints until PostgreSQL/EF Core persistence is introduced in Module 5.
- SignalR `OrderHub` runs on a single instance without a Redis backplane (`AddStackExchangeRedis`), so horizontal multi-instance scale-out is deferred to Module 7.
- Development email delivery writes `.eml` files via `FileEmailSender` and SMS uses `ConsoleSmsSender` behind interfaces (`IEmailSender`, `ISmsSender`).
