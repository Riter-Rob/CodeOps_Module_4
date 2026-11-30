# Day 11 Exercises: Authentication — JWT

## Exercise 1: User Entity & Seeding
- Created `User` entity with `Phone`, `FullName`, `PasswordHash`, `Role` ("Customer", "Restaurant", "Courier").
- Passwords hashed using ASP.NET Core `PasswordHasher<User>`.
- Seeded accounts:
  - Customer: Almaz Bekele (`0911223344`, password: `Password123!`)
  - Restaurant: Yod Abyssinia Manager (`0911334455`, password: `Password123!`)
  - Courier: Dawit Courier (`0911445566`, password: `Password123!`)

## Exercise 2: Registration Endpoint
- Built `POST /api/v1/auth/register`.
- Hashes password before storing.
- Returns `AuthResponseDto` containing `AccessToken`, `RefreshToken`, and `UserSummaryDto` (`Id`, `Phone`, `FullName`, `Role`).
- **Confirmation:** Neither the plain-text password nor `PasswordHash` is included in the HTTP response or logs.

## Exercise 3: Login Endpoint
- Built `POST /api/v1/auth/login`.
- Verifies password using `_hasher.VerifyHashedPassword`.
- On failure returns `401 Unauthorized` with generic error message (`"Invalid phone number or password."`) to prevent user enumeration.
- Returns a 15-minute access token and a 14-day opaque refresh token.

## Exercise 4: JWT Bearer Middleware Configuration
- Configured in `Program.cs`:
  - `ValidateIssuer = true` (`addiseats-api`)
  - `ValidateAudience = true` (`addiseats-clients`)
  - `ValidateLifetime = true` (rejects expired tokens)
  - `ValidateIssuerSigningKey = true` (HMAC-SHA256 signature verification)
  - `ClockSkew = TimeSpan.FromSeconds(30)` (prevents default 5-minute extension)
- `app.UseAuthentication()` is registered after `app.UseRouting()` and before `app.UseAuthorization()`.

## Exercise 5: Protecting Endpoints with [Authorize]
- Decorated `OrdersController` with `[Authorize]`.
- Added `[ProducesResponseType(StatusCodes.Status401Unauthorized)]` across order endpoints.
- **Verification:** An unauthenticated `POST /api/v1/orders` request returns `401 Unauthorized` directly from the Bearer authentication handler without executing controller code or throwing a 500 error.

## Exercise 6: Refresh Token Rotation & Theft Detection
- Implemented in `AuthService.Refresh`:
  - Validates active token (`RevokedUtc == null && DateTime.UtcNow < ExpiresUtc`).
  - Generates new access and refresh tokens.
  - Revokes old token and sets `ReplacedBy = newRefreshToken`.
  - **Theft Detection:** If a previously revoked token is presented again, all active tokens for that user are immediately revoked, preventing replay attacks.

## Exercise 7: Logout & Token Expiration
- `POST /api/v1/auth/logout` sets `RevokedUtc = DateTime.UtcNow` on the stored refresh token.
- **Result Explanation:** A call to a protected endpoint using an already-issued access token within its 15-minute lifetime still succeeds because JWT is stateless and the token itself is valid until `exp`; only new refresh attempts are blocked.

## Exercise 8: Token Claims Inspection
Decoded payload on `jwt.io`:
- `sub`: `"42"` - Stable unique user identifier. Safe for customer to see.
- `jti`: `"a1b2c3d4..."` - Unique GUID token identifier. Safe.
- `name`: `"Almaz Bekele"` - Customer's display name. Safe.
- `role`: `"Customer"` - Authorization role. Safe.
- `iss`: `"addiseats-api"` - Issuer identifier. Safe.
- `aud`: `"addiseats-clients"` - Audience identifier. Safe.
- `exp`: `1773497300` - Absolute UTC expiration timestamp. Safe.
- **Privacy Audit:** No phone numbers, physical addresses, or secret keys are stored in claims.
