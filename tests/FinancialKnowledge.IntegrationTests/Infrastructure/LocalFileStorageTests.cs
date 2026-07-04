using FinancialKnowledge.Infrastructure.Options;
using FinancialKnowledge.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace FinancialKnowledge.IntegrationTests.Infrastructure;

public sealed class LocalFileStorageTests
{
    [Fact]
    public async Task SaveAsync_WritesFileUnderConfiguredRoot()
    {
        var rootPath = Path.Combine(Path.GetTempPath(), "financial-knowledge-tests", Guid.NewGuid().ToString("N"));
        var storage = new LocalFileStorage(Options.Create(new LocalStorageOptions
        {
            RootPath = rootPath
        }));

        await using var content = new MemoryStream("sample report"u8.ToArray());

        var storedFile = await storage.SaveAsync(
            content,
            "report.pdf",
            "application/pdf",
            CancellationToken.None);

        var absolutePath = Path.Combine(rootPath, storedFile.StoragePath.Replace('/', Path.DirectorySeparatorChar));

        Assert.True(File.Exists(absolutePath));
        Assert.StartsWith("documents/", storedFile.StoragePath, StringComparison.Ordinal);
    }
}
