# Day 13 Exercises: API Security

## Exercise 1: Threat Model Answers (Recorded in SECURITY.md)
Completed analysis against the OWASP API Top 10 checklist covering anonymous access, role boundaries, BOLA prevention, over-posting, resource consumption, and error information leakage.

## Exercise 2: Mass Assignment in Registration
- **Test:** Dispatched payload `{"phone": "0911776655", "fullName": "Attacker", "password": "Password123!", "role": "Restaurant"}` to `POST /api/v1/auth/register`.
- **Finding:** The endpoint uses `RegisterRequest` DTO which does not declare `role`.
- **Result:** The entity assignment explicitly sets `user.Role = "Customer"`. The injected role was ignored and attacker remained a regular customer.

## Exercise 3: Money & Identity Injection in Orders
- **Test:** Sent `{"totalEtb": 1.00, "customerId": 999}` in `POST /api/v1/orders`.
- **Result:** `CreateOrderRequest` does not bind `totalEtb` or `customerId`. `TotalEtb` is computed from verified catalog menu prices (`900.00 ETB`) and `CustomerId` is taken from `User.FindFirstValue(ClaimTypes.NameIdentifier)`.

## Exercise 4: Scoped CORS Configuration
Replaced permissive `AllowAnyOrigin()` with configured named origins (`https://addiseats.et` and `http://localhost:5173`), explicit methods (`GET`, `POST`, `PATCH`, `DELETE`), and allowed headers (`Authorization`, `Content-Type`).

## Exercise 5: Security Headers & Server Masking
- Registered `SecurityHeadersMiddleware`:
  - `X-Content-Type-Options: nosniff`
  - `X-Frame-Options: DENY`
  - `Referrer-Policy: no-referrer`
  - `Content-Security-Policy: default-src 'none'`
- Stripped `Server` and `X-Powered-By` headers to prevent framework identification.

## Exercise 6: Request Body & Collection Limits
- Kestrel `MaxRequestBodySize` configured to 2 MB (`2 * 1024 * 1024`).
- Added `[MaxLength(50)]` to `CreateOrderRequest.Items`.
- Clamped restaurant query page size limit to 50 max.
- **Test:** A 10 MB payload sent to the API is rejected with `413 Payload Too Large` at the server transport layer.

## Exercise 7: Secrets Configuration Precedence
- Secret keys are retrieved using `builder.Configuration["Jwt:SigningKey"]`.
- Supported via environment variables (`export Jwt__SigningKey="..."`) and development User Secrets, overriding `appsettings.json` without code modifications.

## Exercise 8: Rate Limiting & Retry-After Header
- Configured fixed window rate limiters:
  - Auth limiter: 5 requests per minute.
  - Orders limiter: 10 requests per minute.
- Exceeding the quota triggers `429 Too Many Requests` with a `Retry-After: 60` HTTP response header.
