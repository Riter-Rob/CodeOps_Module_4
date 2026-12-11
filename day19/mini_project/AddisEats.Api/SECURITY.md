# AddisEats API Security & Threat Model (Day 13)

## Six Threat-Model Assessments

### 1. What can I reach without a token?
- **Audited Endpoints:**
  - `GET /api/v1/restaurants` (browse restaurant catalog)
  - `GET /api/v1/restaurants/{id}` (single restaurant details)
  - `GET /api/v1/restaurants/{id}/menu` (restaurant menu dishes)
  - `POST /api/v1/auth/register` (customer account creation)
  - `POST /api/v1/auth/login` (authentication)
  - `POST /api/v1/auth/refresh` (token refresh)
  - `POST /api/v1/auth/logout` (session termination)
- **Verdict:** Each of these endpoints is genuinely public by business design. All other endpoints require authentication via global `FallbackPolicy`.

### 2. What can I reach with the wrong token?
- A courier token attempting to call `POST /api/v1/restaurants/{id}/menu` is rejected with `403 Forbidden` by the `VerifiedRestaurant` policy.
- A restaurant token attempting to call `POST /api/v1/orders` is rejected with `403 Forbidden` by the `[Authorize(Roles = "Customer")]` restriction.

### 3. What if I change the ID? (BOLA / IDOR)
- Sequential order IDs (e.g. order 101 vs 102) cannot be enumerated across accounts.
- `OrdersController` executes resource-based authorization (`OrderOperations.Read`, `OrderOperations.Cancel`, `OrderOperations.UpdateStatus`) against loaded orders.
- If Customer Dawit attempts to read Customer Almaz's order, the API returns `403 Forbidden`.

### 4. What if I send extra fields? (Mass Assignment / Over-Posting)
- `RegisterRequest` accepts only `Phone`, `FullName`, and `Password`. The `Role` is hard-coded to `"Customer"` server-side.
- `CreateOrderRequest` accepts only target items, restaurant ID, customer name, and area. Fields like `TotalEtb`, `CustomerId`, `Status`, and `IsPaid` cannot be bound and are determined strictly by server logic.

### 5. What if I send far too much? (Resource Exhaustion)
- **Kestrel Body Size:** Capped at 2 MB (`MaxRequestBodySize = 2 * 1024 * 1024`).
- **Collection Limit:** `CreateOrderRequest.Items` capped at 50 items via `[MaxLength(50)]`.
- **Pagination:** Restaurant queries clamp `Limit` between 1 and 50.
- **Rate Limiting:** Auth endpoint limited to 5 requests/minute; orders limited to 10 requests/minute. Exceeding triggers `429 Too Many Requests` with a `Retry-After: 60` header.

### 6. What does the error tell me? (Information Disclosure)
- All unhandled exceptions return RFC 7807 `ProblemDetails` with generic titles and opaque `traceId` values.
- Database connection strings, stack traces, and internal schema details never leak into client responses.
- Authentication failures return generic `"Invalid phone number or password."` to eliminate user enumeration.

---

## Transport and Security Headers

1. **Security Headers:**
   - `X-Content-Type-Options: nosniff`
   - `X-Frame-Options: DENY`
   - `Referrer-Policy: no-referrer`
   - `Content-Security-Policy: default-src 'none'`
2. **Server Obfuscation:** The `Server` and `X-Powered-By` headers are stripped from all outgoing responses.
3. **Transport Security:** `UseHttpsRedirection()` is active, with HSTS (`UseHsts()`) enabled in non-development environments.
4. **CORS:** Restricts allowed origins strictly to `https://addiseats.et` and `http://localhost:5173` with scoped HTTP methods and headers.
5. **SignalR Hub Payloads:** Hub messages push minimal status DTOs (`OrderId`, `Status`, `Version`, `UpdatedAtUtc`) and never carry entities, tokens, phone numbers, or delivery addresses.
6. **SignalR Group Authorization:** Joining `order-{orderId}` via `Watch` runs the `OrderOperations.Read` resource authorization handler and rejects unauthorized callers with a `HubException`.
