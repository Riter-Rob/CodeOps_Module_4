# Addis Eats Web API — Day 08 Capstone (Validation & Error Handling)

## Error Responses by Catalogue Code

### 1. `VALIDATION_FAILED` (400 Bad Request)
Returned when request parameters or body fail data annotation or model binding validation.
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "code": "VALIDATION_FAILED",
  "traceId": "0HN99...:00000001",
  "errors": {
    "phone": [ "Enter a valid Ethiopian mobile number (e.g. 0911223344 or 0711223344)." ]
  }
}
```

### 2. `RESTAURANT_NOT_FOUND` (404 Not Found)
Returned when ordering from or querying a restaurant ID that does not exist.
```json
{
  "title": "Business Rule Error",
  "status": 404,
  "detail": "Restaurant #9999 does not exist.",
  "code": "RESTAURANT_NOT_FOUND",
  "traceId": "0HN99...:00000002"
}
```

### 3. `MENU_ITEM_NOT_FOUND` (422 Unprocessable Entity)
Returned when an ordered item does not belong to the target restaurant.
```json
{
  "title": "Business Rule Error",
  "status": 422,
  "detail": "Menu item #999 does not belong to restaurant #1.",
  "code": "MENU_ITEM_NOT_FOUND",
  "traceId": "0HN99...:00000003"
}
```

### 4. `ORDER_ALREADY_DELIVERED` (409 Conflict)
Returned when attempting to cancel an order that is already delivered.
```json
{
  "title": "Status Conflict",
  "status": 409,
  "detail": "Delivered orders cannot be cancelled.",
  "code": "ORDER_ALREADY_DELIVERED",
  "traceId": "0HN99...:00000004"
}
```

### 5. `INTERNAL_ERROR` (500 Internal Server Error)
Returned by `ExceptionHandlingMiddleware` for unhandled exceptions without leaking stack traces.
```json
{
  "title": "An unexpected error occurred.",
  "status": 500,
  "detail": "An unexpected internal server error occurred.",
  "code": "INTERNAL_ERROR",
  "traceId": "0HN99...:00000005"
}
```

## Self-Check Validation Checklist
- [x] Data annotations applied to `CreateOrderRequest` with custom messages.
- [x] Custom validation attributes `EthiopianMobileAttribute` and `EtbAmountAttribute`.
- [x] `IValidatableObject` applied for scheduled order cross-field validation.
- [x] Client cannot send or tamper with monetary totals; totals are calculated strictly on the server from menu prices.
- [x] `Result<T>` pattern implemented in service layer.
- [x] Global `ExceptionHandlingMiddleware` registered first, logging errors and returning ProblemDetails with trace ID.
