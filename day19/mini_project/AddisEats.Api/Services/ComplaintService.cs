using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using AddisEats.Api.Ai;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IComplaintService
{
    Complaint CreateComplaint(int orderId, int customerId, string text);
    Complaint? GetById(int id);
    Task ClassifyAndUpdateAsync(int complaintId, CancellationToken ct);
}

public class ComplaintService : IComplaintService
{
    private static readonly Regex PhonePattern = new(@"(?:\+251|0)[97]\d{8}", RegexOptions.Compiled);

    private readonly List<Complaint> _complaints = new();
    private readonly object _lock = new();
    private readonly IAiClient _aiClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ComplaintService> _logger;

    public ComplaintService(IAiClient aiClient, IMemoryCache cache, ILogger<ComplaintService> logger)
    {
        _aiClient = aiClient;
        _cache = cache;
        _logger = logger;
    }

    public Complaint CreateComplaint(int orderId, int customerId, string text)
    {
        lock (_lock)
        {
            int nextId = _complaints.Count > 0 ? _complaints.Max(c => c.Id) + 1 : 1;
            var complaint = new Complaint
            {
                Id = nextId,
                OrderId = orderId,
                CustomerId = customerId,
                Text = text,
                Category = ComplaintCategory.Other,
                Confidence = 0.0,
                IsClassified = false,
                CreatedAtUtc = DateTime.UtcNow
            };
            _complaints.Add(complaint);
            _logger.LogInformation("Stored complaint {ComplaintId} for order {OrderId} in default queue", complaint.Id, orderId);
            return complaint;
        }
    }

    public Complaint? GetById(int id)
    {
        lock (_lock)
        {
            return _complaints.FirstOrDefault(c => c.Id == id);
        }
    }

    public async Task ClassifyAndUpdateAsync(int complaintId, CancellationToken ct)
    {
        var complaint = GetById(complaintId);
        if (complaint is null) return;

        int rawLength = complaint.Text.Length;
        string sanitized = PhonePattern.Replace(complaint.Text, "[PHONE]").Trim();
        _logger.LogInformation("Sanitized complaint {ComplaintId} text length before={BeforeLen}, after={AfterLen}",
            complaintId, rawLength, sanitized.Length);

        var cacheKey = $"ai:complaint:{ComputeSha256(sanitized)}";
        if (_cache.TryGetValue(cacheKey, out Classification? cached) && cached is not null)
        {
            _logger.LogInformation("AI cache hit for complaint {ComplaintId}", complaintId);
            ApplyClassification(complaint, cached);
            return;
        }

        var result = await _aiClient.ClassifyComplaintAsync(sanitized, ct);
        if (result.IsSuccess && result.Value is not null)
        {
            _cache.Set(cacheKey, result.Value, TimeSpan.FromHours(24));
            ApplyClassification(complaint, result.Value);
            _logger.LogInformation("Complaint {ComplaintId} classified as {Category} ({Confidence:F2})",
                complaintId, result.Value.Category, result.Value.Confidence);
        }
        else
        {
            _logger.LogWarning("AI classification degraded for complaint {ComplaintId}; keeping Other queue ({Code})",
                complaintId, result.Error?.Code ?? "UNKNOWN");
        }
    }

    private void ApplyClassification(Complaint complaint, Classification classification)
    {
        lock (_lock)
        {
            complaint.Category = classification.Category;
            complaint.Confidence = classification.Confidence;
            complaint.IsClassified = true;
        }
    }

    private static string ComputeSha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
