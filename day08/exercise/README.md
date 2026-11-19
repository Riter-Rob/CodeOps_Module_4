# Day 08 Exercises: Validation & Error Handling

## Exercise 2: EthiopianMobileAttribute Test Results
Regex pattern: `^(?:\+251|0)(?:9|7)\d{8}$`
Tested numbers:
- `0911223344`: Valid (Ethio Telecom local)
- `0711223344`: Valid (Safaricom Ethiopia local)
- `+251911223344`: Valid (Ethio Telecom international)
- `+251711223344`: Valid (Safaricom Ethiopia international)
- `0811223344`: Invalid (Invalid network prefix 08)
- `091122334`: Invalid (Too short — 8 digits instead of 9)
- `091122334455`: Invalid (Too long)
- `abcdefghijk`: Invalid (Non-numeric characters)

## Exercise 3: EtbAmountAttribute
- Checks: `decimal.Round(d, 2) == d` and `d > 0m`.
- Test `480.505`: Rejected (more than 2 decimal places).
- Test `480.50`: Accepted.

## Exercise 4: IValidatableObject Cross-Field Validation
- Implemented: If `IsScheduled == true`, `ScheduledFor` must not be null and must be in the future.
- **One-line explanation:** Property attributes only inspect the single property they decorate, whereas cross-field rules require comparing multiple properties together on the model instance.

## Exercise 5: Result<T> and Error Pattern
Service methods return `Result<T>` instead of throwing for expected domain failures:
- `Result<Order>.Fail("RESTAURANT_NOT_FOUND", "Restaurant does not exist.", 404)`
- `Result<Order>.Fail("RESTAURANT_CLOSED", "Restaurant is currently closed.", 409)`
- `Result<Order>.Fail("MENU_ITEM_NOT_FOUND", "Menu item does not belong to restaurant.", 422)`

## Exercise 6: Server-Side Total Computation
`TotalEtb` was removed from `CreateOrderRequest`. The server calculates totals strictly by multiplying item quantities by canonical prices fetched from the restaurant menu. An attempt by a client to inject a custom or altered price is ignored, preventing client total tampering.

## Exercise 7: Global Exception Middleware
- Registered as first middleware (`app.UseMiddleware<ExceptionHandlingMiddleware>()`).
- Catches unhandled exceptions, logs the error with trace ID, and returns RFC 7807 `ProblemDetails` with HTTP 500 without leaking stack traces or internal implementation details.
