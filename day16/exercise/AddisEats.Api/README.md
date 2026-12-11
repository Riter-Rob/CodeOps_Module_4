# AddisEats Delivery API (Day 16 - WebSockets & Real-Time SignalR)

RESTful food delivery API with real-time order status updates over SignalR (`/hubs/orders`).

## Public & Hub Surface

| Transport | Endpoint / Hub | Auth | Description |
|---|---|---|---|
| HTTP | `GET /api/v1/restaurants` | `[AllowAnonymous]` | List restaurants |
| HTTP | `POST /api/v1/auth/login` | `[AllowAnonymous]` | Issue JWT + refresh token |
| HTTP | `POST /api/v1/orders` | `[Authorize(Roles = "Customer")]` | Place order |
| HTTP | `PATCH /api/v1/orders/{id}/status` | `[Authorize]` + resource check | Update status and broadcast to hub |
| SignalR | `/hubs/orders` (`Watch(orderId)`) | `[Authorize]` + `OrderOperations.Read` | Subscribe to live `OrderStatusChanged` DTO events |

## Cross-Account Watch Attempt Note

When Customer 2 (`Dawit`) connects to `/hubs/orders` with a valid JWT and invokes `Watch(101)` for an order belonging to Customer 1 (`Almaz`), `OrderHub.Watch` runs `IAuthorizationService.AuthorizeAsync(Context.User!, order, OrderOperations.Read)`. Because the check fails, the server throws `new HubException("Not permitted.")`, rejects the group subscription, and the client receives an invocation error instead of joining `order-101`.

## SignalR Scale-Out & Backplane

A SignalR connection holds persistent state bound to the specific server instance that accepted the WebSocket handshake. If you run two API instances behind a load balancer without coordination, a customer connected to Instance A will not receive updates when a restaurant sends `PATCH /api/v1/orders/{id}/status` to Instance B, because Instance B's in-memory `IHubContext` only knows about connections on Instance B.

The fix is a SignalR backplane (such as Redis via `AddSignalR().AddStackExchangeRedis(...)` or Azure SignalR Service). Every API instance publishes hub messages to the backplane, and each instance reads from the backplane and delivers messages to its own connected clients.
