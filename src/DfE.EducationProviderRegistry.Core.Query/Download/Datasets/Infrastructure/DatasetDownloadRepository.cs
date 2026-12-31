using System.Globalization;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;

public sealed class DatasetDownloadRepository : IDatasetDownloadRepository
{
    private readonly IDownloadDatasetBatchOrchestrator _batchOrchestrator;
    private readonly IZipFileMerger _archiveMerger;
    private readonly DatasetDownloadOptions _downloadOptions;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DatasetDownloadRepository> _logger;

    public DatasetDownloadRepository(
        IDownloadDatasetBatchOrchestrator batchOrchestrator,
        IZipFileMerger archiveMerger,
        IOptions<DatasetDownloadOptions> downloadOptions,
        TimeProvider timeProvider,
        ILogger<DatasetDownloadRepository> logger)
    {
        ArgumentNullException.ThrowIfNull(batchOrchestrator);
        ArgumentNullException.ThrowIfNull(archiveMerger);
        ArgumentNullException.ThrowIfNull(downloadOptions);
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentNullException.ThrowIfNull(logger);

        _batchOrchestrator = batchOrchestrator;
        _archiveMerger = archiveMerger;
        _downloadOptions = downloadOptions.Value;
        _timeProvider = timeProvider;
        _logger = logger;

        ArgumentException.ThrowIfNullOrWhiteSpace(_downloadOptions.TempSubfolderName);
    }

    public async Task<DatasetFile?> DownloadDatasetByNameAsync(
        string datasetName,
        string[] fileNameKeys,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(datasetName);
        ArgumentNullException.ThrowIfNull(fileNameKeys);

        if (fileNameKeys.Length == 0)
        {
            return null;
        }

        DateTime downloadDate = _timeProvider.GetUtcNow().UtcDateTime;
        string dateStamp = downloadDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        string archiveBaseName = $"{datasetName}_{dateStamp}";

        IReadOnlyDictionary<
            IDatasetBatchExporter,
            IReadOnlyList<DatasetProfileExportItem>> batches =
                _batchOrchestrator.OrchestrateBatches(fileNameKeys, downloadDate);

        List<DatasetFile> generatedArchives = [];
        bool transferredOwnership = false;

        try
        {
            foreach (KeyValuePair<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batch in batches)
            {
                cancellationToken.ThrowIfCancellationRequested();

                DatasetFile? archive =
                    await batch.Key.ExportAsync(
                        _downloadOptions.TempSubfolderName,
                        archiveBaseName,
                        batch.Value,
                        cancellationToken);

                if (archive is not null)
                {
                    generatedArchives.Add(archive);
                }
            }

            if (generatedArchives.Count == 0)
            {
                return null;
            }

            if (generatedArchives.Count == 1)
            {
                DatasetFile renamed =
                    _archiveMerger
                        .RenameFileArchive(generatedArchives[0], archiveBaseName);

                transferredOwnership = true;
                return renamed;
            }

            DatasetFile merged =
                await _archiveMerger.MergeFilesAsync(
                    archiveBaseName,
                    _downloadOptions.TempSubfolderName,
                    generatedArchives,
                    cancellationToken);

            transferredOwnership = true;
            return merged;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to build dataset archive {ArchiveBaseName} after generating {ArchiveCount} intermediate archives.",
                archiveBaseName,
                generatedArchives.Count);

            throw;
        }
        finally
        {
            if (!transferredOwnership)
            {
                await DisposeArchivesAsync(generatedArchives, _logger, archiveBaseName);
            }
        }
    }

    private static async Task DisposeArchivesAsync(
        IEnumerable<DatasetFile> archives,
        ILogger logger,
        string archiveBaseName)
    {
        foreach (DatasetFile archive in archives)
        {
            try
            {
                await archive.FileStream.DisposeAsync();
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Failed to dispose intermediate archive stream {ArchiveFileName} during cleanup for {ArchiveBaseName}.",
                    archive.Filename,
                    archiveBaseName);
            }
        }
    }
}
