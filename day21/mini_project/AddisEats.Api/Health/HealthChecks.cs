using Microsoft.Extensions.Diagnostics.HealthChecks;
using AddisEats.Api.Services;

namespace AddisEats.Api.Health;

public class DataStoreHealthCheck : IHealthCheck
{
    private readonly IRestaurantService _restaurants;

    public DataStoreHealthCheck(IRestaurantService restaurants)
    {
        _restaurants = restaurants;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var any = _restaurants.GetById(1);
        return Task.FromResult(any is not null
            ? HealthCheckResult.Healthy("In-memory catalog available.")
            : HealthCheckResult.Unhealthy("Catalog unavailable."));
    }
}

public class StorageHealthCheck : IHealthCheck
{
    private readonly string _uploadRoot;

    public StorageHealthCheck(IWebHostEnvironment env, IConfiguration config)
    {
        var configured = config["Storage:UploadPath"];
        _uploadRoot = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "..", "..", "uploads")
            : configured;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!Directory.Exists(_uploadRoot))
            {
                Directory.CreateDirectory(_uploadRoot);
            }
            return Task.FromResult(HealthCheckResult.Healthy("Upload directory accessible."));
        }
        catch (Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy("Upload storage unavailable.", ex));
        }
    }
}
