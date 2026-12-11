# Day 21 Exercises: Capstone Integration (D70)

## Exercise 1 & 2: Completeness Audit & Priority Triage (`docs/AUDIT.md`)
- Audited every Module 4 capability across three columns (`Exists`, `Wired`, `Tested`).
- Closed top-priority gaps: fixed unmatched route constraint returning 401 via `MapFallback(...).AllowAnonymous()`, fixed scoped `INotificationDispatcher` lifetime, removed committed JWT secret from `appsettings.json`, and split readiness/liveness health endpoints.

## Exercise 3: Pipeline Ordering Verification
- Verified canonical `Program.cs` middleware order: `ExceptionHandlingMiddleware` -> `Hsts` -> `HttpsRedirection` -> `SecurityHeadersMiddleware` -> `CorrelationIdMiddleware` -> `RequestTimingMiddleware` -> `UseRouting` -> `UseCors` -> `UseRateLimiter` -> `UseAuthentication` -> `UseAuthorization` -> `MapControllers` / `MapHub` / `MapHealthChecks`.
- `UseCors` runs strictly before `UseAuthentication` so browser preflight `OPTIONS` requests never receive `401`.

## Exercise 4: One Event, Five Listeners Fan-Out
- On `OrderPlacedJob`, `NotificationWorker` isolates each listener inside `try/catch` and logs: `"OrderPlaced dispatched to 5 listeners for order {OrderId}"` (customer email, customer SMS, restaurant alert email, SignalR hub push, and structured audit log).

## Exercise 5: `ValidateOnStart`, `ValidateOnBuild`, and `ValidateScopes`
- Added `[Required]` and `[MinLength(32)]` on `JwtOptions` plus `.ValidateDataAnnotations().ValidateOnStart()` across all 5 options classes (`JwtOptions`, `AiOptions`, `StorageOptions`, `NotificationOptions`, `RateLimitOptions`).
- Enabled `ValidateOnBuild = true` and `ValidateScopes = true` on `Host.UseDefaultServiceProvider`.
- **Observed Startup Failure Without Key:** Booting with empty `Jwt:SigningKey` in `appsettings.json` immediately fails at startup with `OptionsValidationException: DataAnnotation validation failed for 'JwtOptions' members: 'SigningKey' with the error: 'The SigningKey field is required.'`.

## Exercise 6: Failure Drills
- **AI provider off (`Ai:Enabled = false`):** Orders and complaints still return `201 Created`; complaints route silently to `ComplaintCategory.Other`.
- **Mail outbox / SMS failure:** Each channel isolates failure and retries without stopping other listeners or failing `POST /api/v1/orders`.
- **Storage inaccessible:** `/api/v1/health/ready` reports `Unhealthy` while core ordering remains unaffected.

## Exercise 7: Split Health Endpoints (`/live` vs `/ready`)
- `/api/v1/health/live` uses `Predicate = _ => false` (process liveness only).
- `/api/v1/health/ready` checks only hard dependencies (`DataStoreHealthCheck` and `StorageHealthCheck` tagged `"ready"`), excluding email/SMS/AI so degraded optional features never mark the API unready.

## Exercise 8: Clean Documentation & Reproducible Verification
- Assembled all 12 required sections in `README.md`, committed clean `appsettings.json` without secrets, regenerated `docs/openapi.json`, and ran the full live suite twice consecutively (`docs/api-tests.html`).
