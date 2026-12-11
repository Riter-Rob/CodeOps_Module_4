# Day 16 Exercises: WebSockets & Real-Time (SignalR)

## Exercise 1: OrderHub with [Authorize]
- Created `OrderHub` in `Hubs/OrderHub.cs` decorated with `[Authorize]` and mapped it at `/hubs/orders` in `Program.cs`.
- An unauthenticated WebSocket/negotiate request without a token is rejected with `401 Unauthorized`.

## Exercise 2: Query String Token Scoped to `/hubs`
- Configured `JwtBearerEvents.OnMessageReceived` to read `access_token` from the query string only when `Request.Path.StartsWithSegments("/hubs")`.
- **Why the path check matters:** Query strings are often logged by proxies and web servers, so limiting query-string tokens strictly to `/hubs` prevents regular REST endpoints from accepting URL-leaked credentials.

## Exercise 3: Group Subscription and Status DTO Push
- `Watch(int orderId)` adds the connection to `order-{orderId}`.
- `OrderNotifier` injects `IHubContext<OrderHub>` and pushes `OrderStatusPushDto(OrderId, Status, Version, UpdatedAtUtc)` on `OrderStatusChanged`.

## Exercise 4: Client Connection Pattern (`docs/useOrderStatus.js`)
- Built client helper using `accessTokenFactory: () => getAccessToken()` and `withAutomaticReconnect([0, 2000, 5000, 10000])`.

## Exercise 5: BOLA Prevention on Group Join
- Before calling `Groups.AddToGroupAsync`, `OrderHub.Watch` loads the order and checks `_auth.AuthorizeAsync(Context.User!, order, OrderOperations.Read)`.
- **Observed Result:** Before the check, a second customer could subscribe to `order-101` updates. After adding the check, invoking `Watch(101)` as the second customer throws `HubException("Not permitted.")` and denies group membership.

## Exercise 6 & 7: Reconnect Re-join & HTTP Reconciliation
- Added `connection.onreconnected(...)` to re-invoke `Watch(orderId)` and call the HTTP `GET /api/v1/orders/{id}` endpoint.
- **Why HTTP refetch matters:** Without refetching over HTTP after a drop, any status transition that happened while disconnected is missed forever because SignalR delivers updates at-most-once.

## Exercise 8: Scale-Out & Backplane
- Documented in `README.md`: running two instances without a backplane drops cross-server broadcasts; adding a Redis backplane (`AddStackExchangeRedis`) resolves it so all instances forward updates to their local sockets.
