# Day 15 Exercises: Email & Notifications

## Exercise 1: Notification Matrix
Documented event-to-recipient-to-channel matrix in `README.md` covering `OrderPlaced`, `OrderAccepted`, `OrderRejected`, `CourierAssigned`, `OutForDelivery`, `Delivered`, `OrderCancelled`, and `PaymentFailed`.

## Exercise 2: Email Abstraction & Outbox
- Defined `EmailMessage(To, Subject, HtmlBody, TextBody)` requiring both HTML and plain-text alternatives.
- Implemented `FileEmailSender` writing `.eml` files to `outbox/`.
- Outbox directory is added to `.gitignore` to prevent test customer data leaking into git.

## Exercise 3: Templates & Multi-Body Composition
- Implemented templates with both HTML and plain-text representations.
- Plain text provides fallback for text-only email clients, mobile previews, and screen readers.

## Exercise 4: HTML Injection Defense
- **Test:** Seeded customer name containing script tags: `Almaz <script>alert('xss')</script> Bekele`.
- **Sanitization:** Applied `System.Net.WebUtility.HtmlEncode(name)`.
- **Output:** Rendered as `Almaz &lt;script&gt;alert('xss')&lt;/script&gt; Bekele`. The HTML renders harmless text rather than executing JavaScript.

## Exercise 5: Ethiopian Formatting
- Total formatted as `{amount:N2} ETB` (`900.00 ETB`).
- Time converted from UTC to `Africa/Addis_Ababa` (UTC+3) -> `19:40, 30 November 2026`.
- Reference generated as `AE-{year}-{orderId:D4}` -> `AE-2026-0101`.

## Exercise 6: Exponential Backoff & Idempotency Key
- Notifications carry a unique `IdempotencyKey` (`{orderId}:{event}:{recipient}`).
- `NotificationDispatcher` tracks processed keys in memory to prevent duplicate message sends.
- Failed deliveries back off exponentially (100ms, 200ms, 400ms) capped at 3 attempts before moving to dead-letter queue.

## Exercise 7: Decoupled Order Placement
- `OrderService.PlaceOrder` only stores the order and returns `201 Created`.
- `OrdersController` delegates to `INotificationDispatcher.DispatchOrderPlacedAsync` asynchronously.
- `OrderService` has zero references to email or SMS infrastructure.

## Exercise 8: SMS Character Counts & Amharic Encoding
- English SMS: `"Addis Eats: Order AE-2026-0101 confirmed (900.00 ETB). Arriving in Bole soon."` -> 78 characters (fits in 1 standard 160-char GSM-7 segment).
- **Amharic Encoding Impact:** Amharic Ge'ez script characters require UCS-2 (UTF-16) encoding, reducing single-segment message capacity from 160 characters down to 70 characters. A message exceeding 70 characters is split into multiple billable SMS segments.
