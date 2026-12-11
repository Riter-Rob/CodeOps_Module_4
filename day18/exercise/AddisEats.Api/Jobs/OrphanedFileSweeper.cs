using AddisEats.Api.Services;
using AddisEats.Api.Storage;

namespace AddisEats.Api.Jobs;

public class OrphanedFileSweeper : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrphanedFileSweeper> _logger;

    public OrphanedFileSweeper(IServiceScopeFactory scopeFactory, ILogger<OrphanedFileSweeper> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                await SweepAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Orphaned file sweep failed");
            }
        }
    }

    public async Task SweepAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var storage = scope.ServiceProvider.GetRequiredService<IFileStorage>();
        var restaurants = scope.ServiceProvider.GetRequiredService<IRestaurantService>();
        var orders = scope.ServiceProvider.GetRequiredService<IOrderService>();

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in restaurants.GetReferencedPhotoNames())
            referenced.Add(name);
        foreach (var name in orders.GetReferencedPhotoNames())
            referenced.Add(name);

        var storedFiles = await storage.ListFilesAsync(ct);
        int deleted = 0;

        foreach (var file in storedFiles)
        {
            if (ct.IsCancellationRequested) break;
            if (!referenced.Contains(file))
            {
                await storage.DeleteAsync(file, ct);
                deleted++;
            }
        }

        _logger.LogInformation("Orphaned file sweep finished; removed {DeletedCount} orphaned file(s)", deleted);
    }
}
