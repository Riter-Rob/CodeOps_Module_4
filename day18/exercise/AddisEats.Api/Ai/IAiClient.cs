using System.Text.Json;
using System.Text.RegularExpressions;
using AddisEats.Api.Common;

namespace AddisEats.Api.Ai;

public enum ComplaintCategory
{
    Late,
    MissingItem,
    FoodQuality,
    Payment,
    Courier,
    Other
}

public record Classification(ComplaintCategory Category, double Confidence);

public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct);
}

public static class AiResponseParser
{
    private record AiRawClassification(string? Category, double Confidence);

    public static string ExtractJsonBlock(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;

        var trimmed = raw.Trim();
        var fenceMatch = Regex.Match(trimmed, @"```(?:json)?\s*(\{[\s\S]*?\})\s*```", RegexOptions.IgnoreCase);
        if (fenceMatch.Success)
            return fenceMatch.Groups[1].Value.Trim();

        int start = trimmed.IndexOf('{');
        int end = trimmed.LastIndexOf('}');
        if (start >= 0 && end > start)
            return trimmed[start..(end + 1)];

        return trimmed;
    }

    public static Result<Classification> Parse(string rawResponse)
    {
        var json = ExtractJsonBlock(rawResponse);
        if (string.IsNullOrWhiteSpace(json))
        {
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Could not read the AI response.", 502);
        }

        AiRawClassification? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<AiRawClassification>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch (JsonException)
        {
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Could not read the AI response.", 502);
        }

        if (parsed is null)
        {
            return Result<Classification>.Fail("AI_UNPARSEABLE", "Could not read the AI response.", 502);
        }

        if (!Enum.TryParse<ComplaintCategory>(parsed.Category, true, out var category))
        {
            category = ComplaintCategory.Other;
        }

        var confidence = double.IsNaN(parsed.Confidence) || double.IsInfinity(parsed.Confidence)
            ? 0d
            : Math.Clamp(parsed.Confidence, 0d, 1d);

        return Result<Classification>.Ok(new Classification(category, confidence));
    }
}
