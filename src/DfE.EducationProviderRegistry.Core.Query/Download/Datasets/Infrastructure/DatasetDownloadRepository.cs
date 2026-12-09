using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;

public sealed class DatasetDownloadRepository : IDatasetDownloadRepository
{
    private const string OutputDirectory = "exports/datasets";

    private readonly IFileDownloadBackgroundService<DatasetDownloadRepository> _fileDownloadBackgroundService;

    public DatasetDownloadRepository(
        IFileDownloadBackgroundService<DatasetDownloadRepository> fileDownloadBackgroundService)
    {
        ArgumentNullException.ThrowIfNull(fileDownloadBackgroundService);
        _fileDownloadBackgroundService = fileDownloadBackgroundService;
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
        string zipOutputPath = Path.Combine(
            OutputDirectory,
            $"{datasetName}_{downloadDate:yyyyMMdd}.zip");

        List<FileDownloadRequest<DatasetEntity, DatasetDto>> requests = [];

        foreach (string fileKey in fileNameKeys)
        {
            string csvFileName = $"{fileKey}_{downloadDate:yyyyMMdd}.csv";
            requests.Add(BuildRequestForKey(fileKey, csvFileName));
        }

        await _fileDownloadBackgroundService.QueueBatchZipAsync(
            requests,
            zipOutputPath,
            cancellationToken);

        return null;
    }

    private static FileDownloadRequest<DatasetEntity, DatasetDto> BuildRequestForKey(
        string fileKey,
        string csvFileName)
    {
        // Hook up your per-fileKey specification and projection here
        throw new NotImplementedException($"Map specification and projection for '{fileKey}' ({csvFileName}).");
    }

    public sealed class DatasetEntity;

    public sealed class DatasetDto;
}
