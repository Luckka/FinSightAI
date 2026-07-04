using FinancialKnowledge.Application.Documents;
using FinancialKnowledge.Application.Documents.Abstractions;
using FinancialKnowledge.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.Infrastructure.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly LocalStorageOptions _options;

    public LocalFileStorage(IOptions<LocalStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<StoredFile> SaveAsync(
        Stream content,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        var safeFileName = Path.GetFileName(fileName);
        var documentId = Guid.NewGuid().ToString("N");
        var relativePath = Path.Combine("documents", documentId, safeFileName);
        var absoluteRoot = Path.GetFullPath(_options.RootPath);
        var absolutePath = Path.GetFullPath(Path.Combine(absoluteRoot, relativePath));

        if (!absolutePath.StartsWith(absoluteRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Resolved file path is outside the configured storage root.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(absolutePath)!);

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        await using var fileStream = File.Create(absolutePath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return new StoredFile(relativePath.Replace('\\', '/'));
    }

    public Task<Stream> OpenReadAsync(
        string storagePath,
        CancellationToken cancellationToken)
    {
        var absolutePath = ResolvePath(storagePath);
        Stream stream = File.OpenRead(absolutePath);
        return Task.FromResult(stream);
    }

    private string ResolvePath(string storagePath)
    {
        var normalizedPath = storagePath.Replace('/', Path.DirectorySeparatorChar);
        var absoluteRoot = Path.GetFullPath(_options.RootPath);
        var absolutePath = Path.GetFullPath(Path.Combine(absoluteRoot, normalizedPath));

        if (!absolutePath.StartsWith(absoluteRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Resolved file path is outside the configured storage root.");
        }

        return absolutePath;
    }
}
