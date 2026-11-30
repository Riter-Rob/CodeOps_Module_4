# AddisEats Delivery API (Day 15 - Event-Driven Email & Notifications)

RESTful food delivery API implementing decoupled event notifications, multi-channel dispatching (Email + SMS), HTML template encoding, Addis Ababa localization, and idempotent retry delivery.

## Notification Matrix

| Event | Customer | Restaurant | Courier | Enforced Channel |
|---|---|---|---|---|
| `OrderPlaced` | Email + SMS | Email | — | `EmailChannel`, `SmsChannel` |
| `OrderAccepted` | SMS | — | — | `SmsChannel` |
| `OrderRejected` | Email + SMS | — | — | `EmailChannel`, `SmsChannel` |
| `CourierAssigned` | SMS | — | SMS | `SmsChannel` |
| `OutForDelivery` | SMS | — | — | `SmsChannel` |
| `Delivered` | Email | Email (daily digest) | — | `EmailChannel` |
| `OrderCancelled` | Email | Email | SMS (if assigned) | `EmailChannel`, `SmsChannel` |
| `PaymentFailed` | Email + SMS | — | — | `EmailChannel`, `SmsChannel` |

## Decoupled Event Architecture

- **Independent Order Service:** `OrderService` does not reference `IEmailSender` or SMTP. It completes order placement, saves state, and returns `201 Created` immediately.
- **Asynchronous Dispatcher:** `INotificationDispatcher` receives events and delegates to registered channels (`IEnumerable<INotificationChannel>`).
- **Development Outbox:** `FileEmailSender` writes `.eml` files to an `outbox/` directory outside source control, preventing mock emails from leaving the local machine.

## Ethiopian Formatting & Localization

- **Timezone:** Converts UTC timestamps to `Africa/Addis_Ababa` (UTC+3) before rendering (e.g. `19:40, 30 November 2026`).
- **Currency:** Explicitly formatted as `{amount:N2} ETB` (e.g., `900.00 ETB`).
- **Order Reference:** Customer-friendly reference string formatted as `AE-{YYYY}-{orderId:D4}` (e.g., `AE-2026-0101`).
- **SMS Constraints:** Normalizes phone numbers to E.164 standard (`+2519...`). SMS messages stay strictly under 160 characters for ASCII text (and under 70 characters for Amharic script).

## Security & Resilience

1. **HTML Injection Defense:** All dynamic values inserted into HTML templates are encoded using `System.Net.WebUtility.HtmlEncode`.
2. **Subject Line Privacy:** Email subject lines remain generic (`"Your Addis Eats Order Confirmation"`) without embedding sensitive personal data, amounts, or delivery neighborhoods.
3. **Idempotent Retries:** Every notification generates a deterministic `IdempotencyKey`. Retries back off exponentially (100ms, 200ms, 400ms) and duplicate delivery attempts are discarded. Unresolvable failures are routed to a dead-letter queue.
