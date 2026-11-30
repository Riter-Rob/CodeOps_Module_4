# Addis Eats Web API — Day 09 Capstone (Middleware & Filters)

## Pipeline Architecture (Line-by-Line Breakdown)

1. `app.UseMiddleware<ExceptionHandlingMiddleware>()`  
   **Position:** Outermost middleware.  
   **Reason:** Must wrap every downstream middleware and controller so any unhandled failure is converted to an RFC 7807 ProblemDetails payload without leaking internal stack traces.

2. `app.UseMiddleware<CorrelationIdMiddleware>()`  
   **Position:** Immediately after exception handling, before logging.  
   **Reason:** Extracts or assigns `X-Correlation-Id` and attaches it to `HttpContext.TraceIdentifier` and logger scopes so all subsequent log lines (including timing logs) contain the correlation ID.

3. `app.UseMiddleware<RequestTimingMiddleware>()`  
   **Position:** Before routing and controller execution.  
   **Reason:** Measures end-to-end request latency and logs warnings for requests exceeding 1000ms.

4. `app.UseSwagger()` and `app.UseSwaggerUI()`  
   **Position:** Development environment filter.  
   **Reason:** Serves OpenAPI documentation and interactive UI.

5. `app.UseHttpsRedirection()`  
   **Position:** Before endpoint routing.  
   **Reason:** Enforces encrypted HTTPS traffic.

6. `app.UseCors("frontend")`  
   **Position:** Before routing.  
   **Reason:** Handles HTTP OPTIONS preflight calls from the browser before routing attempts to match action verbs.

7. `app.UseRouting()`  
   **Position:** Before endpoint execution and branch mapping.  
   **Reason:** Resolves matching endpoints from URL templates.

8. `app.Map("/admin", ...)`  
   **Position:** Branch pipeline for `/admin`.  
   **Reason:** Applies `ApiKeyMiddleware` to verify `X-Api-Key` and short-circuits unauthorized requests before reaching protected administrative logic.

9. `// app.UseRateLimiter();` *(Positioned for Day 63)*  
   `// app.UseAuthentication();` *(Positioned for Day 61)*  
   `// app.UseAuthorization();` *(Positioned for Day 62)*  
   `app.UseAuthorization();`  
   **Position:** After routing and before endpoints.  
   **Reason:** Evaluates permissions on the selected route.

10. `app.MapControllers()`  
    **Position:** Terminal middleware.  
    **Reason:** Invokes controller actions with registered action filters (`AuditActionFilter`).

## Self-Check Validation Checklist
- [x] No scoped service injected into any middleware constructor.
- [x] `ExceptionHandlingMiddleware` registered outermost.
- [x] Correlation ID appears in response headers (`X-Correlation-Id`) and error payloads.
- [x] `ApiKeyMiddleware` demonstrates short-circuiting on the `/admin` branch.
- [x] `AuditActionFilter` audits action names and argument counts.
- [x] Canonical pipeline matches the architecture specification with dated/commented future lines.
