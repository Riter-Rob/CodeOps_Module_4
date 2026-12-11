# AddisEats Delivery API (Day 18 - Concurrency & Background Jobs)

RESTful food delivery API with a bounded `Channel<T>` background job queue, scoped `IServiceScopeFactory` worker processing, and scheduled background maintenance services.

## Addis Eats Job Map

| Work | Queue | If It Is Lost |
|---|---|---|
| Order confirmation email | `JobQueue` (in-process bounded `Channel<T>`, durable DB recommended in Module 5) | Customer is not told |
| Order confirmation SMS | `JobQueue` | Customer is not told |
| Restaurant new-order alert | `JobQueue` | Restaurant does not start cooking |
| Live status push | None — direct SignalR push | Screen updates late |
| Complaint classification | In-memory `JobQueue` | Routed to default `Other` queue |
| Orphaned file sweep | Scheduled (`OrphanedFileSweeper`, hourly) | Disk grows slightly |
| Restaurant daily digest | Scheduled (`DailyDigestWorker`, 21:00 Addis time) | One digest is missed |

## Off-Request-Path Latency Comparison

- **Before (awaited email/SMS inside `POST /api/v1/orders`):** HTTP response waited for file/provider I/O and retry backoffs (~120–850 ms depending on transient delay).
- **After (`_jobQueue.EnqueueAsync`):** `POST /api/v1/orders` writes the job to the bounded `Channel<IBackgroundJob>` in memory and immediately returns `201 Created` (< 10 ms), while `NotificationWorker` drains the queue asynchronously using a fresh `IServiceScope` per job.

## Concurrency & Shutdown Safeguards

- **Zero `.Result` or `.Wait()` calls:** Async all the way from controller actions to background handlers.
- **Thread-safe singletons:** `JobQueue` uses `Channel.CreateBounded<IBackgroundJob>(1000)`, `MetricsService` uses `Interlocked.Increment`, and `NotificationDispatcher` tracks idempotency with `ConcurrentDictionary` and dead-letters with `ConcurrentQueue`.
- **Clean shutdown:** `HostOptions.ShutdownTimeout` is set to 30 seconds and `stoppingToken` is passed to every `Task.Delay` and async loop.
- **No request cancellation tokens in queued jobs:** Controllers pass `CancellationToken.None` when enqueuing so client disconnects never cancel already-accepted background work.
