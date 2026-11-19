# Addis Eats API Contract — Endpoint Design Document

This document defines the HTTP REST contract for the **Addis Eats** backend API (`/api/v1`).

### Design Guidelines Followed:
- **Noun-Based Resource Modeling:** Paths use plural nouns (`/restaurants`, `/orders`, `/payments`). No action verbs are in the path.
- **RESTful Resource Hierarchy:** Identifiers live in the path (e.g. `/restaurants/{id}/menu-items`).
- **Query Parameter Refinement:** Filtering, sorting, and pagination live in the query string (`?area=Bole&page=1`).
- **Standardized Status Codes:**
  - Creation returns `201 Created` with a `Location` header.
  - Deletions with no response body return `204 No Content`.
  - Malformed client payloads return `400 Bad Request` or `422 Unprocessable Entity` (never `500`).
  - Unauthenticated calls return `401 Unauthorized`; permission failures return `403 Forbidden`.

---

## Endpoint Specification Table

| # | Method | Path | One-Line Purpose | Success Code | Likely Failure Code | Notes / Payload |
|---|---|---|---|---|---|---|
| **1** | `POST` | `/api/v1/auth/tokens` | Authenticate with phone number and password to obtain a bearer token | `200 OK` | `401 Unauthorized` | Invalid phone/password returns 401 |
| **2** | `GET` | `/api/v1/restaurants` | List restaurants filtered by neighborhood and paginated | `200 OK` | `400 Bad Request` | Supports `?area=Bole&page=1&pageSize=10` |
| **3** | `GET` | `/api/v1/restaurants/{id}` | Retrieve details and profile for a specific restaurant | `200 OK` | `404 Not Found` | Returns 404 if restaurant ID does not exist |
| **4** | `POST` | `/api/v1/restaurants` | Register a new restaurant partner profile in the system | `201 Created` | `422 Unprocessable Entity` | Fails with 422 if tax number or phone is duplicate |
| **5** | `GET` | `/api/v1/restaurants/{id}/menu-items` | Retrieve all menu items offered by a specific restaurant | `200 OK` | `404 Not Found` | Filter by `?category=tibs` |
| **6** | `POST` | `/api/v1/restaurants/{id}/menu-items` | Add a new menu item to a restaurant's catalog | `201 Created` | `403 Forbidden` | Non-manager / non-owner callers receive 403 |
| **7** | `DELETE` | `/api/v1/restaurants/{id}/menu-items/{itemId}` | Remove a menu item from the restaurant catalog | `204 No Content` | `404 Not Found` | Returns 204 with empty body upon successful deletion |
| **8** | `POST` | `/api/v1/orders` | Submit and place a new food delivery order | `201 Created` | `400 Bad Request` | Fails with 400 if item quantity is zero or missing |
| **9** | `GET` | `/api/v1/orders` | Retrieve order history for the authenticated customer | `200 OK` | `401 Unauthorized` | Requires valid `Authorization: Bearer` token |
| **10** | `GET` | `/api/v1/orders/{id}` | Fetch real-time status and item summary of an order | `200 OK` | `404 Not Found` | Returns 404 if order ID does not exist |
| **11** | `PATCH` | `/api/v1/orders/{id}/status` | Update order progression (e.g., Preparing, OutForDelivery) | `200 OK` | `409 Conflict` | Fails with 409 if trying to cancel an already delivered order |
| **12** | `DELETE` | `/api/v1/orders/{id}` | Cancel an order before preparation starts | `204 No Content` | `409 Conflict` | Fails with 409 if order is already in kitchen preparation |
| **13** | `POST` | `/api/v1/payments/telebirr` | Initiate an ETB mobile wallet payment through TeleBirr | `201 Created` | `422 Unprocessable Entity` | Fails with 422 if amount is negative or phone format is invalid |
| **14** | `GET` | `/api/v1/payments/{id}` | Check verification status of a mobile payment transaction | `200 OK` | `404 Not Found` | Returns 404 if transaction reference does not exist |

---

## Self-Check Validation Checklist
- [x] **No path contains a verb** (`/orders`, `/restaurants/{id}/menu-items`, `/payments/telebirr`).
- [x] **Every collection is plural** (`/restaurants`, `/menu-items`, `/orders`, `/payments`, `/tokens`).
- [x] **Every row has both a success code and a failure code**.
- [x] **No row returns 200 for a creation** (`POST /api/v1/orders`, `POST /api/v1/restaurants`, etc., return `201 Created`).
- [x] **Nothing returns 500 for bad client input** (Uses `400 Bad Request` or `422 Unprocessable Entity`).
- [x] **All endpoints versioned** under `/api/v1`.
