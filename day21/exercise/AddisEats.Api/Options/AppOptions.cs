using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Options;

public class JwtOptions
{
    [Required]
    public string Issuer { get; set; } = "";

    [Required]
    public string Audience { get; set; } = "";

    [Required, MinLength(32)]
    public string SigningKey { get; set; } = "";
}

public class AiOptions
{
    public bool Enabled { get; set; }
    public string BaseUrl { get; set; } = "https://api.openai.com";
    public string Model { get; set; } = "small-fast-model";
    public string ApiKey { get; set; } = "";
}

public class StorageOptions
{
    public string UploadPath { get; set; } = "";
}

public class NotificationOptions
{
    public string OutboxDir { get; set; } = "";
}

public class RateLimitOptions
{
    [Range(1, 1000)]
    public int AuthPermitLimit { get; set; } = 5;

    [Range(1, 1000)]
    public int OrdersPermitLimit { get; set; } = 10;
}
