using AddisEats.Api.Notifications;
using AddisEats.Api.Services;

namespace AddisEats.Api.Jobs;

public class NotificationWorker : BackgroundService
{
    private readonly JobQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(JobQueue queue, IServiceScopeFactory scopeFactory, ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NotificationWorker started");

        try
        {
            await foreach (var job in _queue.ReadAllAsync(stoppingToken))
            {
                if (stoppingToken.IsCancellationRequested)
                    break;

                try
                {
                    await HandleJobAsync(job, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Background job failed: {JobType}", job.GetType().Name);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }

        _logger.LogInformation("NotificationWorker stopping with {PendingCount} unprocessed job(s)", _queue.PendingCount);
    }

    private async Task HandleJobAsync(IBackgroundJob job, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();

        switch (job)
        {
            case OrderPlacedJob placed:
                int listenerCount = 0;
                try
                {
                    var placedDispatcher = scope.ServiceProvider.GetRequiredService<INotificationDispatcher>();
                    await placedDispatcher.DispatchOrderPlacedAsync(placed.Order, placed.RestaurantEmail, ct);
                    listenerCount += 3; // customer email, customer SMS, restaurant alert
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Notification listener failed for order {OrderId}", placed.Order.Id);
                }

                try
                {
                    var notifier = scope.ServiceProvider.GetRequiredService<IOrderNotifier>();
                    await notifier.StatusChangedAsync(placed.Order.Id, placed.Order.Status, placed.Order.Version, ct);
                    listenerCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "SignalR hub listener failed for order {OrderId}", placed.Order.Id);
                }

                _logger.LogInformation("OrderPlaced dispatched to {ListenerCount} listeners for order {OrderId}",
                    listenerCount + 1, placed.Order.Id); // +1 for audit log line
                break;

            case OrderStatusJob statusJob:
                var statusDispatcher = scope.ServiceProvider.GetRequiredService<INotificationDispatcher>();
                await statusDispatcher.DispatchStatusUpdateAsync(statusJob.Order, statusJob.NewStatus, ct);
                break;

            case ClassifyComplaintJob complaintJob:
                var complaintService = scope.ServiceProvider.GetRequiredService<IComplaintService>();
                await complaintService.ClassifyAndUpdateAsync(complaintJob.ComplaintId, ct);
                break;
        }
    }
}
