# AddisEats Delivery API (Day 11 - Authentication & JWT)

RESTful food delivery API with JWT Bearer authentication, password hashing, and rotating refresh tokens.

## Authentication Architecture

1. **Password Security:**
   - Passwords are never stored in plain text or logged.
   - Hashed using ASP.NET Core `PasswordHasher<User>` (PBKDF2 with HMAC-SHA256 and unique per-user salt).
2. **Access Tokens:**
   - Stateless JWT signed with HMAC-SHA256 (`sub`, `jti`, `name`, `role`, `iss`, `aud`, `exp`).
   - Short 15-minute lifespan: limits window of vulnerability if intercepted.
   - Note on signing key: currently configured in `appsettings.json` as a temporary setup until Day 63 moves secrets to user-secrets / environment variables.
3. **Refresh Tokens:**
   - 14-day cryptographically secure opaque strings stored on the server.
   - Rotated on every use: each refresh issues a new access/refresh pair and marks the previous refresh token revoked (`ReplacedBy`).
   - Reuse / theft detection: presenting a revoked token revokes all active sessions for that user.
4. **Validation Pipeline:**
   - `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, and `ValidateIssuerSigningKey` are all enabled with a strict 30-second `ClockSkew`.
   - `UseAuthentication()` runs immediately after `UseRouting()` and before `UseAuthorization()`.

## Authentication Endpoints

| Method | Endpoint | Description | Status Codes |
|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Register customer with hashed password | `201 Created`, `400 Bad Request`, `409 Conflict` |
| `POST` | `/api/v1/auth/login` | Authenticate and issue access + refresh tokens | `200 OK`, `401 Unauthorized` |
| `POST` | `/api/v1/auth/refresh` | Exchange refresh token for fresh pair (rotation) | `200 OK`, `401 Unauthorized` |
| `POST` | `/api/v1/auth/logout` | Revoke active refresh token | `204 No Content` |

## Protected Routes

- `POST /api/v1/orders` - Requires `[Authorize]`. Returns `401 Unauthorized` without a valid Bearer token.
- `GET /api/v1/orders/{id}` - Requires `[Authorize]`. Returns `401 Unauthorized` without a valid Bearer token.
- `PATCH /api/v1/orders/{id}/status` - Requires `[Authorize]`. Returns `401 Unauthorized`.
- `DELETE /api/v1/orders/{id}` - Requires `[Authorize]`. Returns `401 Unauthorized`.
- Public browse routes (`/api/v1/restaurants`, `/api/v1/restaurants/{id}`, `/api/v1/restaurants/{id}/menu`) allow anonymous access (`[AllowAnonymous]`).
