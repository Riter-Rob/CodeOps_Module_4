using AddisEats.Api.Common;

namespace AddisEats.Api.Validation;

public static class FileSignatureValidator
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    private static readonly Dictionary<string, byte[][]> Signatures = new()
    {
        [".jpg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".jpeg"] = new[] { new byte[] { 0xFF, 0xD8, 0xFF } },
        [".png"] = new[] { new byte[] { 0x89, 0x50, 0x4E, 0x47 } },
        [".webp"] = new[] { new byte[] { 0x52, 0x49, 0x46, 0x46 } } // RIFF
    };

    public static async Task<Result<bool>> ValidateImageAsync(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
        {
            return Result<bool>.Fail("FILE_EMPTY", "The uploaded file is empty.", 400);
        }

        if (file.Length > MaxFileSize)
        {
            return Result<bool>.Fail("FILE_TOO_LARGE", "Maximum permitted file size is 5 MB.", 400);
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            return Result<bool>.Fail("FILE_TYPE_NOT_ALLOWED", "Only JPEG, PNG, and WebP images are accepted.", 400);
        }

        await using var stream = file.OpenReadStream();
        var header = new byte[8];
        int bytesRead = await stream.ReadAsync(header.AsMemory(0, 8), ct);

        // Always rewind stream after reading magic bytes
        if (stream.CanSeek)
        {
            stream.Position = 0;
        }

        if (bytesRead < 4)
        {
            return Result<bool>.Fail("FILE_CORRUPTED", "The file is corrupted or too short.", 400);
        }

        if (Signatures.TryGetValue(ext, out var allowedSigs))
        {
            bool match = allowedSigs.Any(sig => header.Take(sig.Length).SequenceEqual(sig));
            if (!match)
            {
                return Result<bool>.Fail("INVALID_SIGNATURE", "The file contents do not match its declared image format.", 400);
            }
        }

        return Result<bool>.Ok(true);
    }
}
