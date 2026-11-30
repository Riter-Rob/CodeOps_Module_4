# AddisEats Delivery API (Day 10)

RESTful food delivery API for Addis Ababa with structured logging and OpenAPI (Swagger) documentation.

## Implemented Routes

| Method | Route | Description | Produces / Status Codes |
|---|---|---|---|
| `GET` | `/api/v1/restaurants` | List and search restaurants with area/fee filters | `200 OK` (list of restaurants) |
| `GET` | `/api/v1/restaurants/{id}` | Retrieve single restaurant by ID | `200 OK`, `404 Not Found` |
| `GET` | `/api/v1/restaurants/{id}/menu` | Retrieve menu items for a restaurant | `200 OK`, `404 Not Found` |
| `GET` | `/api/v1/orders/{id}` | Retrieve order status and details | `200 OK`, `404 Not Found` |
| `POST` | `/api/v1/orders` | Place a new order with validation | `201 Created`, `400 Bad Request`, `404 Not Found`, `409 Conflict`, `422 Unprocessable` |
| `PATCH` | `/api/v1/orders/{id}/status` | Update order delivery lifecycle status | `200 OK`, `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| `DELETE` | `/api/v1/orders/{id}` | Cancel an active order | `204 No Content`, `404 Not Found`, `409 Conflict` |
| `GET` | `/admin` | Admin dashboard (requires `X-Api-Key`) | `200 OK`, `401 Unauthorized` |
| `GET` | `/swagger` | Interactive Swagger UI documentation | `200 OK` |
| `GET` | `/swagger/v1/swagger.json` | OpenAPI 3.0 JSON specification | `200 OK` |

## Logging Policy

AddisEats adheres to privacy and structured logging practices:
1. **Message Templates:** All log messages use semantic parameter placeholders (e.g., `Order {OrderId} placed for {TotalEtb} ETB in {Area}`). String interpolation (`$"{...}"`) is forbidden in logging calls.
2. **Personal Data Masking:**
   - Phone numbers are masked in all log outputs (`091***44`).
   - Customer street/house numbers are never logged; only high-level delivery neighborhoods (`Bole`, `Piassa`) are recorded.
   - Passwords, API keys, and sensitive tokens are strictly excluded from logs.
3. **Correlation Tracking:** `CorrelationIdMiddleware` assigns or propagates `X-Correlation-Id`, attaching `CorrelationId` and `Path` to the ambient log scope so all downstream log entries share the identifier.
4. **Log Levels:**
   - `Microsoft` and EF Core logs are silenced to `Warning` to reduce noise.
   - `AddisEats` application logs run at `Debug` in development and `Information` in production.

## Accessing Swagger UI

1. Run the application:
   ```bash
   dotnet run
   ```
2. Open your browser and navigate to:
   ```
   http://localhost:5000/swagger
   ```
   or view the OpenAPI JSON directly at:
   ```
   http://localhost:5000/swagger/v1/swagger.json
   ```
