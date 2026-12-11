namespace AddisEats.Api.Services;

public interface IMetricsService
{
    void RecordRequest();
    long GetRequestCount();
}

public class MetricsService : IMetricsService
{
    private long _requestCount;

    public void RecordRequest() => Interlocked.Increment(ref _requestCount);

    public long GetRequestCount() => Interlocked.Read(ref _requestCount);
}
