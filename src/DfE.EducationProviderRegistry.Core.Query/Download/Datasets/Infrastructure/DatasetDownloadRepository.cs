using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;

public sealed class DatasetDownloadRepository : IDatasetDownloadRepository
{
    private readonly IDownloadDatasetBatchOrchestrator _batchOrchestrator;
    private readonly IZipFileMerger _archiveMerger;
    private readonly DatasetDownloadOptions _downloadOptions;

    public DatasetDownloadRepository(
        IDownloadDatasetBatchOrchestrator batchOrchestrator,
        IZipFileMerger archiveMerger,
        IOptions<DatasetDownloadOptions> downloadOptions)
    {
        ArgumentNullException.ThrowIfNull(batchOrchestrator);
        ArgumentNullException.ThrowIfNull(archiveMerger);
        ArgumentNullException.ThrowIfNull(downloadOptions);

        _batchOrchestrator = batchOrchestrator;
        _archiveMerger = archiveMerger;
        _downloadOptions = downloadOptions.Value;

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

        DateTime downloadDate = DateTime.Now;
        string archiveBaseName = $"{datasetName}_{downloadDate:yyyyMMdd}";

        IReadOnlyDictionary<
            IDatasetBatchExporter,
            IReadOnlyList<DatasetProfileExportItem>> batches =
                _batchOrchestrator.OrchestrateBatches(fileNameKeys, downloadDate);

        List<DatasetFile> generatedArchives = [];

        try
        {
            foreach (KeyValuePair<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batch in batches)
            {
                cancellationToken.ThrowIfCancellationRequested();

                DatasetFile? archive = await batch.Key.ExportAsync(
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
                return _archiveMerger
                    .RenameFileArchive(generatedArchives[0], archiveBaseName);
            }

            return await _archiveMerger
                .MergeFilesAsync(
                    archiveBaseName,
                    _downloadOptions.TempSubfolderName,
                    generatedArchives,
                    cancellationToken);
        }
        catch
        {
            foreach (DatasetFile archive in generatedArchives)
            {
                await archive.FileStream.DisposeAsync();
            }

            throw;
        }
    }
}
