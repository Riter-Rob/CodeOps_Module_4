# Day 07 Exercises: REST API Design

## Exercise 1: Route Table
See the full route table documented in [Mini-Project README.md](file:///d:/IBT_BACKEND/CodeOps_Module4/day07/mini_project/AddisEats.Api/README.md).

## Exercise 2: Path Segment Classification
- Identifiers belong in the path (`/restaurants/{id}`, `/orders/{id}`).
- Filters belong in the query string (`?area=Bole`, `?page=1&limit=20`).
- No query parameters are placed in path segments.

## Exercise 3: Verb Rewrites for Non-CRUD Actions
Cancelling an order:
1. `PATCH /api/v1/orders/{id}/status` with `{ "status": "Cancelled" }` *(Selected: standard REST state transition on sub-resource)*.
2. `POST /api/v1/orders/{id}/cancellations` with `{ "reason": "Customer request" }`.
3. `POST /api/v1/orders/{id}/cancel`.
**Reason:** State transitions are cleanly expressed as PATCH operations modifying the status property.

## Exercise 4: Error Catalogue
| Code | Status | Default Message |
|---|---|---|
| `VALIDATION_FAILED` | 400 | One or more validation errors occurred. |
| `RESTAURANT_NOT_FOUND` | 404 | The requested restaurant was not found. |
| `ORDER_NOT_FOUND` | 404 | The requested order was not found. |
| `MENU_ITEM_NOT_FOUND` | 404 | The requested menu item was not found. |
| `RESTAURANT_CLOSED` | 409 | This restaurant is currently closed for orders. |
| `ORDER_ALREADY_DELIVERED` | 409 | Delivered orders cannot be cancelled. |
| `AMOUNT_INVALID` | 422 | The monetary amount is invalid. |
| `PAYMENT_DECLINED` | 402 | Payment could not be processed by TeleBirr. |

## Exercise 5: Status Code Justifications
- **Search returning no rows:** `200 OK` with `[]` — The query ran successfully and accurately reports zero matches.
- **Cancelling an already delivered order:** `409 Conflict` — The request clashes with the current state of the order.
- **Request with negative ETB total:** `422 Unprocessable Entity` (or 400) — The payload is syntactically valid JSON but semantically invalid.
- **Courier attempting to edit a menu:** `403 Forbidden` — The user is authenticated, but their role does not have permission to modify menus.

## Exercise 6: Badly Designed API Rewrite
1. `POST /createRestaurant` -> `POST /api/v1/restaurants` (removed verb)
2. `GET /getRestaurants` -> `GET /api/v1/restaurants` (removed verb, plural)
3. `GET /restaurant?id=5` -> `GET /api/v1/restaurants/5` (id moved to path)
4. `POST /updateRestaurant` -> `PUT /api/v1/restaurants/5` (noun path, idempotent verb)
5. `GET /deleteRestaurant?id=5` -> `DELETE /api/v1/restaurants/5` (used DELETE verb, removed verb from path)
6. `GET /restaurant/menu/items/all` -> `GET /api/v1/restaurants/5/menu` (simplified nesting)
7. `POST /addMenuItem` -> `POST /api/v1/restaurants/5/menu-items` (scoped resource)
8. `POST /placeOrder` -> `POST /api/v1/orders` (standard plural noun)
9. `GET /orders/user?id=10` -> `GET /api/v1/orders?userId=10` (query parameter for filtering)
10. `POST /cancelOrder?id=20` -> `PATCH /api/v1/orders/20/status` (state transition)
11. `GET /searchRestaurantsByName?name=yod` -> `GET /api/v1/restaurants?name=yod` (filter in query string)
12. `POST /telebirrPayment` -> `POST /api/v1/payments/telebirr` (noun-based payment initiation)

## Exercise 7: Protocol Tradeoffs
- **Public Mobile App (REST):** Standard HTTP caching, straightforward CDN acceleration, and ubiquitous native HTTP client support make REST ideal for mobile clients over cellular networks.
- **Internal Service-to-Service (gRPC):** Strongly typed Protobuf contracts, multiplexed HTTP/2 streaming, and minimal serialization overhead offer maximum throughput and lower latency for microservices.
- **Multi-Resource Dashboard (GraphQL):** A single request can query across restaurants, order metrics, couriers, and finances without requiring multiple round trips or over-fetching unwanted data.

## Exercise 8: Unknown Query Parameters Policy
- **Policy:** Ignore unknown query parameters.
- **Reason:** Client forward compatibility and flexibility with analytics/tracking query tags without crashing valid calls.
