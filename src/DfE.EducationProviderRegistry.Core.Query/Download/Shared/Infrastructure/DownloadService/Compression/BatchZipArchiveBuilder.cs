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

        string fullOutputPath = Path.GetFullPath(zipOutputPath);
        string? zipDir = Path.GetDirectoryName(fullOutputPath);
        if (!string.IsNullOrWhiteSpace(zipDir))
        {
            Directory.CreateDirectory(zipDir);
        }

        string tempOutputPath = $"{fullOutputPath}.{Guid.NewGuid():N}.tmp";
        bool completed = false;

        try
        {
            await using (FileStream zipStream = new(
                tempOutputPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: bufferSize,
                useAsync: true))
            {
                await using ZipArchive archive = new(
                    zipStream,
                    ZipArchiveMode.Create,
                    leaveOpen: true);

                foreach ((string entryName, string sourceFilePath) in entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ArgumentException.ThrowIfNullOrWhiteSpace(entryName);
                    ArgumentException.ThrowIfNullOrWhiteSpace(sourceFilePath);

                    string normalizedEntryName = NormalizeEntryName(entryName);
                    ZipArchiveEntry entry = archive.CreateEntry(normalizedEntryName, CompressionLevel.Optimal);

                    await using Stream entryStream = await entry.OpenAsync(cancellationToken);
                    await using FileStream sourceStream = new(
                        sourceFilePath,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        bufferSize: bufferSize,
                        useAsync: true);

                    await sourceStream.CopyToAsync(entryStream, bufferSize, cancellationToken);
                }
            }

            File.Move(tempOutputPath, fullOutputPath, overwrite: true);
            completed = true;
        }
        finally
        {
            if (!completed)
            {
                _fileCleanupHandler.TryDeleteFile(tempOutputPath);
            }
        }
    }

    private static string NormalizeEntryName(string entryName)
    {
        string normalized = entryName.Replace('\\', '/').Trim();
        if (normalized.StartsWith('/') ||
            normalized.Split('/', StringSplitOptions.RemoveEmptyEntries).Contains(".."))
        {
            throw new ArgumentException($"Invalid ZIP entry name '{entryName}'.", nameof(entryName));
        }

        return normalized;
    }
}
