using AddisEats.Api.Notifications;

namespace AddisEats.Api.Jobs;

public class DailyDigestWorker : BackgroundService
{
    private static readonly TimeZoneInfo AddisTz =
        TimeZoneInfo.CreateCustomTimeZone("Addis_Ababa", TimeSpan.FromHours(3), "Addis Ababa Time", "EAT");

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DailyDigestWorker> _logger;

    public DailyDigestWorker(IServiceScopeFactory scopeFactory, ILogger<DailyDigestWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = ComputeDelayUntilNextAddis2100(DateTime.UtcNow);
            try
            {
                await Task.Delay(delay, stoppingToken);
                await SendDailyDigestAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Daily digest job failed");
            }
        }
    }

    public static TimeSpan ComputeDelayUntilNextAddis2100(DateTime utcNow)
    {
        var localNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, AddisTz);
        var nextRunLocal = localNow.Date.AddHours(21);
        if (localNow >= nextRunLocal)
        {
            nextRunLocal = nextRunLocal.AddDays(1);
        }
        return nextRunLocal - localNow;
    }

    private async Task SendDailyDigestAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var message = new EmailMessage(
            "digest@example.com",
            "Addis Eats Daily Order Summary",
            "<p>Your daily restaurant summary is ready.</p>",
            "Your daily restaurant summary is ready."
        );

        await emailSender.SendAsync(message, ct);
        _logger.LogInformation("Restaurant daily digest dispatched at 21:00 Addis time");
    }
}
