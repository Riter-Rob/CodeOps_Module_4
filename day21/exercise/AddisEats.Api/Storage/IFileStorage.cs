namespace AddisEats.Api.Storage;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct);
    Task DeleteAsync(string storedName, CancellationToken ct);
    Task<IReadOnlyList<string>> ListFilesAsync(CancellationToken ct);
}

public class LocalFileStorage : IFileStorage
{
    private readonly string _storageRoot;
    private readonly ILogger<LocalFileStorage> _logger;

    public LocalFileStorage(IWebHostEnvironment env, IConfiguration config, ILogger<LocalFileStorage> logger)
    {
        _logger = logger;
        var configured = config["Storage:UploadPath"];
        _storageRoot = string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(env.ContentRootPath, "..", "..", "uploads")
            : configured;

        if (!Directory.Exists(_storageRoot))
        {
            Directory.CreateDirectory(_storageRoot);
        }
    }

    public async Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct)
    {
        var fullPath = ResolveSafePath(storedName);
        var dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true);
        await content.CopyToAsync(fileStream, ct);

        _logger.LogInformation("Saved file {StoredName} to local storage", storedName);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct)
    {
        var fullPath = ResolveSafePath(storedName);
        if (!File.Exists(fullPath))
        {
            _logger.LogWarning("File not found in storage: {StoredName}", storedName);
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct)
    {
        var fullPath = ResolveSafePath(storedName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted old file {StoredName}", storedName);
        }
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<string>> ListFilesAsync(CancellationToken ct)
    {
        if (!Directory.Exists(_storageRoot))
        {
            return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
        }

        var files = Directory.GetFiles(_storageRoot)
            .Select(Path.GetFileName)
            .Where(name => !string.IsNullOrEmpty(name))
            .Select(name => name!)
            .ToList();

        return Task.FromResult<IReadOnlyList<string>>(files);
    }

    private string ResolveSafePath(string storedName)
    {
        var root = Path.GetFullPath(_storageRoot);
        var full = Path.GetFullPath(Path.Combine(root, storedName));

        if (!full.StartsWith(root + Path.DirectorySeparatorChar) && full != root)
        {
            throw new InvalidOperationException("Invalid path traversal attempted.");
        }

        return full;
    }
}
