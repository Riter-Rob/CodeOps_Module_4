# Addis Eats Web API — Day 07 Capstone (Week 12 REST API Design)

## Route Table

| Method | Path | Purpose | Success Code | Likely Failure Code | Notes |
|---|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | List restaurants (filtered/paged) | `200 OK` | `400 Bad Request` | Supports `area`, `areas`, `maxFeeEtb`, `page`, `limit` (max 50) |
| `GET` | `/api/v1/restaurants/{id:int}` | Get single restaurant | `200 OK` | `404 Not Found` | `RESTAURANT_NOT_FOUND` on 404 |
| `GET` | `/api/v1/restaurants/{id:int}/menu` | Get restaurant menu | `200 OK` | `404 Not Found` | 404 if restaurant missing; 200 `[]` if menu empty |
| `GET` | `/api/v1/orders/{id:int}` | Get single order | `200 OK` | `404 Not Found` | `ORDER_NOT_FOUND` on 404 |
| `POST` | `/api/v1/orders` | Place a new order | `201 Created` | `400 Bad Request` | Returns `Location` header to new order |
| `PATCH` | `/api/v1/orders/{id:int}/status` | Update order progression | `200 OK` | `400 Bad Request`, `404 Not Found`, `409 Conflict` | 409 `ORDER_ALREADY_DELIVERED` if cancelling delivered order |
| `DELETE` | `/api/v1/orders/{id:int}` | Cancel order | `204 No Content` | `404 Not Found`, `409 Conflict` | Empty body on 204 |

## Error Catalogue

| Code | HTTP Status | Description / When Returned |
|---|---|---|
| `VALIDATION_FAILED` | `400 Bad Request` | Field missing, malformed, or invalid enum value. |
| `RESTAURANT_NOT_FOUND` | `404 Not Found` | Target restaurant ID does not exist in the database. |
| `ORDER_NOT_FOUND` | `404 Not Found` | Target order ID does not exist in the database. |
| `MENU_ITEM_NOT_FOUND` | `404 Not Found` | Target menu item ID does not exist. |
| `RESTAURANT_CLOSED` | `409 Conflict` | Ordering outside restaurant opening hours. |
| `ORDER_ALREADY_DELIVERED` | `409 Conflict` | Attempted cancellation of an order that has already been delivered. |
| `AMOUNT_INVALID` | `422 Unprocessable` | Monetary amount is negative, zero, or has excessive decimals. |
| `PAYMENT_DECLINED` | `402 Payment Required` | TeleBirr or payment gateway refused transaction. |

## Self-Check Validation Checklist
- [x] All paths use nouns, plural, lowercase, and hyphenated names.
- [x] Identifiers live in path; filters live in query string.
- [x] Nesting strictly $\le 2$ levels (`/restaurants/{id}/menu`).
- [x] Distinct 200, 201, and 204 responses used accurately.
- [x] Consistent ProblemDetails response for all errors with custom `code` extension.
- [x] Pagination limit is capped at 50 (`Math.Clamp(query.Limit, 1, 50)`).
