using System.Threading.Channels;
using AddisEats.Api.Models;

namespace AddisEats.Api.Jobs;

public interface IBackgroundJob { }

public record OrderPlacedJob(Order Order, string RestaurantEmail) : IBackgroundJob;
public record OrderStatusJob(Order Order, OrderStatus NewStatus) : IBackgroundJob;
public record ClassifyComplaintJob(int ComplaintId) : IBackgroundJob;

public class JobQueue
{
    private readonly Channel<IBackgroundJob> _channel;

    public JobQueue()
    {
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait
        };
        _channel = Channel.CreateBounded<IBackgroundJob>(options);
    }

    public int PendingCount => _channel.Reader.Count;

    public ValueTask EnqueueAsync(IBackgroundJob job, CancellationToken ct = default)
        => _channel.Writer.WriteAsync(job, ct);

    public IAsyncEnumerable<IBackgroundJob> ReadAllAsync(CancellationToken ct)
        => _channel.Reader.ReadAllAsync(ct);
}
