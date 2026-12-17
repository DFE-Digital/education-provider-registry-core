using System.IO.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed class BatchZipArchiveBuilder : IBatchZipArchiveBuilder
{
    private readonly ITempFileCleanupHandler _fileCleanupHandler;

    public BatchZipArchiveBuilder(
        ITempFileCleanupHandler fileCleanupHandler)
    {
        ArgumentNullException.ThrowIfNull(fileCleanupHandler);

        _fileCleanupHandler = fileCleanupHandler;
    }

    public async Task BuildZipAsync(
        string zipOutputPath,
        IReadOnlyCollection<(string EntryName, string SourceFilePath)> entries,
        int bufferSize,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zipOutputPath);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(bufferSize, 0);

        string? zipDir = Path.GetDirectoryName(zipOutputPath);
        if (!string.IsNullOrWhiteSpace(zipDir))
        {
            Directory.CreateDirectory(zipDir);
        }

        if (File.Exists(zipOutputPath))
        {
            _fileCleanupHandler.TryDeleteFile(zipOutputPath);
        }

        await using FileStream zipStream =
            new(
                zipOutputPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: bufferSize,
                useAsync: true);

        using ZipArchive archive = new(zipStream, ZipArchiveMode.Create, leaveOpen: false);

        foreach ((string entryName, string sourceFilePath) in entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentException.ThrowIfNullOrWhiteSpace(entryName);
            ArgumentException.ThrowIfNullOrWhiteSpace(sourceFilePath);

            ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

            await using Stream entryStream = await entry.OpenAsync(cancellationToken);
            await using FileStream sourceStream = new(
                sourceFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: bufferSize,
                useAsync: true);

            await sourceStream.CopyToAsync(entryStream, cancellationToken);
        }
    }
}
