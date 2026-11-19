# Day 09 Exercises: Middleware & Filters

## Exercise 1: CorrelationIdMiddleware
- Checks `X-Correlation-Id` header on incoming request; if absent, generates `Guid.NewGuid().ToString("N")`.
- Sets `context.TraceIdentifier = id`.
- Adds `X-Correlation-Id` to response headers.
- Pushes `CorrelationId` into logging scope via `_logger.BeginScope(...)`.

## Exercise 2: RequestTimingMiddleware
- Measures request processing time with `Stopwatch`.
- Logs at `LogLevel.Information` when duration $\le 1000\text{ ms}$.
- Logs at `LogLevel.Warning` when duration $> 1000\text{ ms}$ (slow request warning threshold).

## Exercise 4: ApiKeyMiddleware on Map Branch
- `app.Map("/admin", adminApp => { adminApp.UseMiddleware<ApiKeyMiddleware>(); ... })`.
- If `X-Api-Key` header is missing or invalid, short-circuits with `401 Unauthorized` without calling next middleware.

## Exercise 5: Scoped Service Lifetime Trap in Convention Middleware
- When a scoped service is injected into a convention middleware constructor, it gets captured for the lifetime of the application singleton, causing request state to leak across multiple concurrent requests.
- Moving the scoped service parameter to `InvokeAsync(HttpContext context, IOrderService orderService)` ensures a fresh scoped instance is resolved per HTTP request.

## Exercise 7: AuditActionFilter vs Middleware
- `AuditActionFilter` implements `IActionFilter` to access `context.ActionDescriptor.DisplayName` and `context.ActionArguments`.
- **One-line explanation:** Action arguments and action descriptor metadata only exist after MVC routing and model binding have completed, which middleware cannot see because it operates before and outside the MVC action pipeline.

## Exercise 8: Canonical Pipeline Documentation
See the full pipeline order breakdown in [Mini-Project README.md](file:///d:/IBT_BACKEND/CodeOps_Module4/day09/mini_project/AddisEats.Api/README.md).
