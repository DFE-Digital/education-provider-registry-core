using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;

public sealed class DatasetBatchExporter<TAggregate, TDto> : IDatasetBatchExporter
    where TAggregate : class
    where TDto : class, new()
{
    private readonly IZipExporter<TAggregate> _zipExporter;
    private readonly Func<ConfiguredSpecificationProfile, bool> _canHandle;
    private readonly string _fileArchiveSuffix;

    public DatasetBatchExporter(
        IZipExporter<TAggregate> zipExporter,
        Func<ConfiguredSpecificationProfile, bool> canHandle,
        string fileArchiveSuffix)
    {
        ArgumentNullException.ThrowIfNull(zipExporter);
        ArgumentNullException.ThrowIfNull(canHandle);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileArchiveSuffix);

        _zipExporter = zipExporter;
        _canHandle = canHandle;
        _fileArchiveSuffix = fileArchiveSuffix;
    }

    public bool CanHandle(ConfiguredSpecificationProfile specificationProfile)
    {
        ArgumentNullException.ThrowIfNull(specificationProfile);
        return _canHandle(specificationProfile);
    }

    public Task<DatasetFile?> ExportAsync(
        string tempSubfolderName,
        string fileArchiveBaseName,
        IReadOnlyList<DatasetProfileExportItem> items,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tempSubfolderName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileArchiveBaseName);
        ArgumentNullException.ThrowIfNull(items);

        if (items.Count == 0)
        {
            return Task.FromResult<DatasetFile?>(null);
        }

        List<FileBatchItem<TAggregate>> fileBatchItems =
            [.. items.Select(item =>
                new FileBatchItem<TAggregate>(
                    item.FileNameKey,
                    item.CsvFileName))];

        return _zipExporter
            .ExportFileBatchToZipAsync<TDto>(
                tempSubfolderName,
                $"{fileArchiveBaseName}_{_fileArchiveSuffix}",
                fileBatchItems,
                cancellationToken);
    }
}
