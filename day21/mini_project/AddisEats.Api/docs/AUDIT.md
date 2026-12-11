# Module 4 Completeness Audit

## Capability Audit Table

| Capability | Exists | Wired | Tested |
|---|---|---|---|
| Project structure, DI, DTOs | Y | Y | Y |
| Health endpoints (`/health/live`, `/health/ready`) | Y | Y | Y |
| Attribute routing & `:int` route constraints | Y | Y | Y |
| Paging, filtering, clamped limits | Y | Y | Y |
| Validation attributes, `IValidatableObject`, `Result<T>` | Y | Y | Y |
| Error catalogue & `ProblemDetails` | Y | Y | Y |
| Middleware pipeline & correlation IDs | Y | Y | Y |
| Structured logging & PII redaction | Y | Y | Y |
| Swagger & `docs/openapi.json` | Y | Y | Y |
| Register, login, refresh rotation, logout | Y | Y | Y |
| `AddJwtBearer` with 4 validations & 30s skew | Y | Y | Y |
| Roles, `VerifiedRestaurant` policy, `FallbackPolicy` | Y | Y | Y |
| Resource authorization handlers (`OrderCustomer/Restaurant/Courier`) | Y | Y | Y |
| Scoped CORS, security headers, body/collection caps | Y | Y | Y |
| Rate limiting (`429` + `Retry-After`) & secrets outside repo | Y | Y | Y |
| Multipart uploads, magic-byte check, GUID storage | Y | Y | Y |
| Authorized private reads (`no-store`) & public menu cache | Y | Y | Y |
| Email & SMS behind interfaces, templates, HTML encoding | Y | Y | Y |
| Idempotent retries & dead-letter handling | Y | Y | Y |
| SignalR `OrderHub` with query-string auth & `OrderOperations.Read` | Y | Y | Y |
| `IAiClient`, 4 validation steps, SHA256 cache, feature flag | Y | Y | Y |
| Bounded `Channel<T>` `JobQueue`, `NotificationWorker`, scheduled jobs | Y | Y | Y |
| `ValidateOnStart` options, `ValidateOnBuild`, `ValidateScopes` | Y | Y | Y |

---

## Priority Gap Triage

1. **Must fix today (Closed):**
   - Route constraint `GET /api/v1/restaurants/abc` previously hit `FallbackPolicy` (returning `401` instead of `404`). Fixed with `MapFallback(...).AllowAnonymous()`.
   - `NotificationDispatcher` singleton/scoped mismatch fixed by registering `INotificationDispatcher` as Scoped with thread-safe concurrent state, passing `ValidateOnBuild` and `ValidateScopes`.
   - Moved `Jwt:SigningKey` out of committed `appsettings.json` (`""`) and added `ValidateOnStart()` across all 5 options classes.
2. **Must fix this week (Closed):**
   - Split `/api/v1/health` into `/api/v1/health/live` (liveness) and `/api/v1/health/ready` (readiness checks for hard dependencies only).
   - Verified 5-listener fan-out logging on `OrderPlaced` (`NotificationWorker`).
3. **Should have a test (Tracked):**
   - Live SignalR WebSocket reconnect & AI HTTP failure drill are verified manually/by unit checks; full automated WebSocket client runner deferred to Module 6 integration tests.
4. **Known and accepted (Documented in README):**
   - In-memory collections reset on restart until PostgreSQL integration in Module 5.
   - Single-instance SignalR hub (no Redis backplane configured yet).
   - File-based `.eml` email outbox and console SMS simulator for local development.
