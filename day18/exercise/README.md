# Day 18 Exercises: Concurrency & Background Jobs

## Exercise 1: Job Map
Documented the complete job map in `README.md` covering queue type and loss consequence for every deferred task.

## Exercise 2 & 3: Bounded `Channel<T>` & `IServiceScopeFactory`
- Created `JobQueue` backed by `Channel.CreateBounded<IBackgroundJob>(1000)` and registered as singleton.
- Created `NotificationWorker : BackgroundService` injecting `IServiceScopeFactory` (not scoped services directly).
- **Captive dependency check:** Injecting a scoped dependency (e.g. `IFileStorage` or `INotificationDispatcher`) directly into a `BackgroundService` constructor throws `InvalidOperationException: Cannot consume scoped service from singleton` at startup when scope validation is enabled. Creating one `using var scope = _scopeFactory.CreateScope()` per job resolves this cleanly.

## Exercise 4: Move Email Off Request Path
- `OrdersController.Create` now calls `await _jobQueue.EnqueueAsync(new OrderPlacedJob(...), CancellationToken.None)` and returns `201 Created` immediately.
- Recorded response time before/after in `README.md`.

## Exercise 5: Hourly Orphaned File Sweeper
- Added `OrphanedFileSweeper : BackgroundService` running hourly with `await Task.Delay(TimeSpan.FromHours(1), stoppingToken);`.
- Passing `stoppingToken` ensures shutdown stops immediately without waiting an hour.

## Exercise 6: Atomic Counter (`Interlocked`)
- Created `MetricsService` using `Interlocked.Increment(ref _requestCount)` instead of non-atomic `_count++` so concurrent requests never lose increments.

## Exercise 7: Audit for `.Result` and `.Wait()`
- Searched the entire codebase for `.Result`, `.Wait(`, and `Thread.Sleep`.
- Found **0** blocking Task calls (`context.Result` in `AuditActionFilter` is the MVC property, not `Task.Result`).

## Exercise 8: Request CancellationToken vs Background Jobs
- Enqueuing a job with `HttpContext.RequestAborted` causes the background job to throw `OperationCanceledException` and abort immediately if the client closes the connection right after `POST`.
- Fixed by always passing `CancellationToken.None` on `EnqueueAsync` and letting `NotificationWorker` manage cancellation via its own `stoppingToken`.
