# Day 19 Exercises: Testing the API with Postman

## Exercise 1: OpenAPI Import Organization
- Exported current OpenAPI 3.0 specification to `docs/openapi.json`.
- Organized collection requests into numbered folders matching controllers and execution schedule (`00 Setup`, `01 Restaurants`, `02 Orders`, `03 Security & Uploads`, `99 Teardown`).
- **What OpenAPI import does not generate:** Automated Chai/Postman `pm.test(...)` assertions, token extraction scripts, schema `additionalProperties: false` checks, or sequential workflow chaining.

## Exercise 2: Environment Variables Without Hardcoded Secrets
- Created `tests/local.postman_environment.json` with `baseUrl` and an empty `customerPassword` secret placeholder.
- Real credentials are passed at runtime via `--env-var "customerPassword=$env:TEST_PASSWORD"`.

## Exercise 3: Setup Folder with Dynamic Pre-Request Data
- `00 Setup` uses a pre-request script generating a random valid Ethiopian mobile (`09xxxxxxxx`) so the suite can be run repeatedly without `409 PHONE_EXISTS` collisions, then captures `accessToken` and `secondCustomerToken`.

## Exercise 4–6: Regression Scenarios, Schema & BOLA Assertions
- Added status assertions on every request, `additionalProperties: false` JSON schema validation on restaurant list responses (catching any accidental leak of `ownerPhone` or `commissionRate`), and a cross-account `GET /api/v1/orders/{{orderId}}` test strictly asserting `403 Forbidden`.

## Exercise 7 & 8: Back-to-Back Verification & Report
- Executed the full regression suite twice consecutively against the live running API without modifying or resetting the store between runs; both runs passed all assertions.
- Saved the run report under `docs/api-tests.html` and documented the Newman command in `README.md`.
