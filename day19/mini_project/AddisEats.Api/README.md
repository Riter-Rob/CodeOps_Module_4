# AddisEats Delivery API (Day 19 - Testing the API with Postman)

RESTful food delivery API with an automated Postman/Newman regression suite (`tests/AddisEats.postman_collection.json`) and generated HTML test report (`docs/api-tests.html`).

## Running the Regression Suite

Start the API:
```bash
dotnet run --urls http://localhost:5299
```

Run the Postman suite twice with Newman:
```bash
newman run tests/AddisEats.postman_collection.json \
  --environment tests/local.postman_environment.json \
  --env-var "customerPassword=Password123!" \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export docs/api-tests.html
```

## Covered Regression Scenarios

1. `GET /api/v1/health` -> `200 OK`
2. `POST /api/v1/auth/register` (dynamic phone) -> `201 Created`, captures token, no `passwordHash`
3. `POST /api/v1/auth/login` (Customer 2) -> `200 OK`, captures `secondCustomerToken`
4. `GET /api/v1/restaurants?page=1&limit=5` -> `200 OK`, strict `RestaurantDto` JSON schema (`additionalProperties: false`)
5. `GET /api/v1/restaurants?page=2&limit=5` -> `200 OK`, differs from page 1
6. `GET /api/v1/restaurants/1` -> `200 OK`, no `ownerPhone` or `commissionRate`
7. `GET /api/v1/restaurants/99999` -> `404 Not Found` (`RESTAURANT_NOT_FOUND`)
8. `GET /api/v1/restaurants/abc` -> `404 Not Found` (route constraint)
9. `GET /api/v1/orders/101` (no token) -> `401 Unauthorized`
10. `POST /api/v1/orders` (with client-supplied `totalEtb: 1.00`) -> `201 Created`, `Location` header, server computes `900.00`
11. `POST /api/v1/orders` (missing `area`) -> `400 Bad Request` naming `Area`
12. `GET /api/v1/orders/{id}` (Customer 2 token) -> `403 Forbidden`
13. `POST /api/v1/menu-items/1/photo` (renamed `.exe` as `.jpg`) -> `400 Bad Request` (`INVALID_SIGNATURE`)
14. `POST /api/v1/auth/login` (>5 requests/min) -> `429 Too Many Requests` with `Retry-After` header
15. `DELETE /api/v1/orders/{id}` -> `204 No Content`
