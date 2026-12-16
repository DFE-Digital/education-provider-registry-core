using System.IO.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed class ZipFileMerger : ZipOperationBase, IZipFileMerger
{
    private const string ZipExtension = ".zip";

    public ZipFileMerger(ILogger<ZipFileMerger>? logger = null)
        : base(logger){
    }

    public DatasetFile RenameFileArchive(DatasetFile source, string fileArchiveBaseName)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileArchiveBaseName);
        ArgumentNullException.ThrowIfNull(source.FileStream);

        string normalizedBaseName = BuildNormalizedBaseName(fileArchiveBaseName);
        string fileName = $"{normalizedBaseName}{ZipExtension}";
        Stream sourceStream = source.FileStream;

        return new DatasetFile(
            fileName,
            source.DataType,
            source.DataFormat,
            sourceStream.Length,
            sourceStream);
    }

    public async Task<DatasetFile> MergeFilesAsync(
        string fileArchiveBaseName,
        string tempSubfolderName,
        IReadOnlyList<DatasetFile> sourceFiles,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileArchiveBaseName);
        ArgumentException.ThrowIfNullOrWhiteSpace(tempSubfolderName);
        ArgumentNullException.ThrowIfNull(sourceFiles);

        if (sourceFiles.Count == 0)
        {
            throw new ArgumentException(
                "At least one source archive is required.", nameof(sourceFiles));
        }

        if (sourceFiles.Count == 1)
        {
            return RenameFileArchive(sourceFiles[0], fileArchiveBaseName);
        }

        DatasetFile? merged =
            await ExecuteStagedZipAsync(
                tempSubfolderName,
                fileArchiveBaseName,
                (_, zipOutputPath) =>
                    WriteMergedArchiveAsync(zipOutputPath, sourceFiles, cancellationToken),
                onErrorAsync: () =>
                    DisposeSourceArchivesAsync(sourceFiles),
                verifyOutputExists: false,
                cancellationToken: cancellationToken);

        return merged
            ?? throw new InvalidOperationException("Merged archive result was null.");
    }

    private static string BuildNormalizedBaseName(string archiveBaseName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(archiveBaseName);

        string normalized =
            Path.GetFileNameWithoutExtension(archiveBaseName.Trim());

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException(
                "Archive base name must produce a valid non-empty file name.",
                nameof(archiveBaseName));
        }

        return normalized;
    }

    private static async Task WriteMergedArchiveAsync(
        string mergedZipPath,
        IReadOnlyList<DatasetFile> sourceArchives,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mergedZipPath);
        ArgumentNullException.ThrowIfNull(sourceArchives);

        await using FileStream outputStream = new(
            mergedZipPath,
            FileMode.CreateNew,
            FileAccess.ReadWrite,
            FileShare.None,
            bufferSize: StreamBufferSize,
            options: FileOptions.Asynchronous);

        using ZipArchive destinationArchive =
            new(outputStream, ZipArchiveMode.Create, leaveOpen: false);

        foreach (DatasetFile? archiveFile in sourceArchives)
        {
            ArgumentNullException.ThrowIfNull(archiveFile);
            ArgumentNullException.ThrowIfNull(archiveFile.FileStream);

            Stream sourceStream = archiveFile.FileStream;

            await using (sourceStream)
            {
                if (sourceStream.CanSeek)
                {
                    sourceStream.Position = 0;
                }

                using ZipArchive sourceArchive =
                    new(sourceStream, ZipArchiveMode.Read, leaveOpen: true);

                foreach (ZipArchiveEntry entry in sourceArchive.Entries)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    ZipArchiveEntry destEntry =
                        destinationArchive.CreateEntry(
                            entry.FullName, CompressionLevel.Optimal);

                    await using Stream entryStream = entry.Open();
                    await using Stream destEntryStream = destEntry.Open();
                    await entryStream.CopyToAsync(destEntryStream, cancellationToken);
                }
            }
        }
    }

    private async Task DisposeSourceArchivesAsync(IReadOnlyList<DatasetFile> sourceArchives)
    {
        ArgumentNullException.ThrowIfNull(sourceArchives);

        foreach (DatasetFile? archiveFile in sourceArchives)
        {
            if (archiveFile?.FileStream is null)
            {
                continue;
            }

            try
            {
                await archiveFile.FileStream.DisposeAsync();
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                Logger?.LogWarning(
                    ex,
                    "Failed to dispose source archive stream during merge cleanup.");
            }
        }
    }
}
