# Day 10 Exercises: Logging & API Documentation

## Exercise 1: Structured Logging Templates
- Converted log calls from string interpolation/concatenation to structured semantic templates:
  - Bad: `_logger.LogInformation($"Order {order.Id} placed for {order.TotalEtb}");`
  - Good: `_logger.LogInformation("Order {OrderId} placed for {TotalEtb} ETB in {Area}", order.Id, order.TotalEtb, order.Area);`
- Enables searchability by individual keys (`OrderId`, `TotalEtb`, `Area`) in log aggregators without string parsing.

## Exercise 2: Log Level Configuration
Configured in `appsettings.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning",
      "AddisEats": "Debug"
    }
  }
}
```
**Volume Impact:** Suppressing framework noise at `Information` level reduces log lines per request by ~70%, while keeping application-level `Debug` logs visible during development.

## Exercise 3: Correlation ID in Downstream Log Scopes
- The correlation ID injected by `CorrelationIdMiddleware` via `_logger.BeginScope(...)` attaches `CorrelationId` and `Path` to the ambient logging scope.
- **One-line explanation:** Any log statement executed within the downstream pipeline (including inside `OrderService`) automatically inherits the ambient scope properties without explicit parameter passing.

## Exercise 4: Personal Data Audit & Redaction
Audited log items and applied privacy safeguards:
- **Phone Numbers:** Masked to show only the network prefix and last 3 digits (`091***44`) instead of full phone numbers.
- **Tokens and Credentials:** Never logged at any severity level.
- **Customer Addresses:** Logged only at the neighborhood/area level (`Bole`), never specific street or house numbers.
- **Request Bodies:** Full raw payloads are never dumped to the log.

## Exercise 5 & 6: Swagger Schema & XML Documentation
Enabled in `.csproj`:
```xml
<GenerateDocumentationFile>true</GenerateDocumentationFile>
<NoWarn>$(NoWarn);1591</NoWarn>
```
Actions decorated with `[ProducesResponseType]` and XML `<summary>` / `<response>` tags to produce an OpenAPI 3.0 specification with complete schemas and status codes.

## Exercise 7: Controller Grouping with Tags
- Controllers decorated with `[Tags("Restaurants")]` and `[Tags("Orders")]`.
- Document metadata configured via `OpenApiInfo` with title and description.

## Exercise 8: OpenAPI Export
Exported to `docs/openapi.json` for import into Postman and API client code generation.
