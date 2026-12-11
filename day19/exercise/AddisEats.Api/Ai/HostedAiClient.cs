using System.Net.Http.Json;
using System.Text.Json;
using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

public class HostedAiClient : IAiClient
{
    private const string SystemPrompt =
        "You classify customer complaints for a food delivery service in Addis Ababa.\n" +
        "Reply with JSON only, no prose:\n" +
        "{ \"category\": \"...\", \"confidence\": 0.0 }\n" +
        "category must be exactly one of:\n" +
        "Late, MissingItem, FoodQuality, Payment, Courier, Other\n" +
        "If unsure, use Other with low confidence.";

    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<HostedAiClient> _logger;

    public HostedAiClient(HttpClient http, IConfiguration config, ILogger<HostedAiClient> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        var apiKey = _config["Ai:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return Result<Classification>.Fail("AI_UNAVAILABLE", "AI provider is not configured.", 503);
        }

        var modelName = _config["Ai:Model"] ?? "small-fast-model";
        var request = new
        {
            model = modelName,
            temperature = 0,
            max_tokens = 60,
            messages = new object[]
            {
                new { role = "system", content = SystemPrompt },
                new { role = "user", content = $"<complaint>\n{text}\n</complaint>" }
            }
        };

        try
        {
            using var res = await _http.PostAsJsonAsync("/v1/chat/completions", request, ct);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("AI provider returned HTTP {StatusCode}", (int)res.StatusCode);
                return Result<Classification>.Fail("AI_UNAVAILABLE", "AI classification service is unavailable.", 502);
            }

            using var doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var root = doc.RootElement;

            if (root.TryGetProperty("usage", out var usage))
            {
                int totalTokens = usage.TryGetProperty("total_tokens", out var tt) ? tt.GetInt32() : 0;
                _logger.LogInformation("AI classification consumed {TotalTokens} tokens", totalTokens);
            }

            var content = root
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "";

            return AiResponseParser.Parse(content);
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("AI provider call timed out or was cancelled");
            return Result<Classification>.Fail("AI_TIMEOUT", "AI classification timed out.", 504);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AI provider request failed");
            return Result<Classification>.Fail("AI_UNAVAILABLE", "AI classification failed.", 502);
        }
    }
}

public class FakeAiClient : IAiClient
{
    private readonly ILogger<FakeAiClient> _logger;

    public FakeAiClient(ILogger<FakeAiClient> logger)
    {
        _logger = logger;
    }

    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        _logger.LogInformation("AI feature flag is disabled; routing complaint to default Other queue");
        return Task.FromResult(Result<Classification>.Ok(new Classification(ComplaintCategory.Other, 0.0)));
    }
}
