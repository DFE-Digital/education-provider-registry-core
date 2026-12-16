using System.IO.Compression;
using DfE.Core.Libraries.QueryEngine;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.CsvExporter;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DownloadQueue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService;

public sealed class FileDownloadBackgroundService<TInput> : IFileDownloadBackgroundService<TInput>
{
    private const int StreamBufferSize = 32 * 1024;
    private const string TempBatchSubfolder = "dfe-epr-batch-zip";

    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly ILogger<FileDownloadBackgroundService<TInput>>? _logger;

    public FileDownloadBackgroundService(
        IBackgroundTaskQueue taskQueue,
        ILogger<FileDownloadBackgroundService<TInput>>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(taskQueue);

        _taskQueue = taskQueue;
        _logger = logger;
    }

    public async Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(downloadRequest);
        cancellationToken.ThrowIfCancellationRequested();

        await _taskQueue.QueueBackgroundWorkItemAsync(
            async (serviceProvider, token) =>
            {
                using CancellationTokenSource linkedCts =
                    CancellationTokenSource.CreateLinkedTokenSource(token, cancellationToken);
                CancellationToken effectiveToken = linkedCts.Token;

                IQueryEngine<IQueryable> queryEngine =
                    serviceProvider.GetRequiredService<IQueryEngine<IQueryable>>();

                IPostgresCsvExporter postgresCsvExporter =
                    serviceProvider.GetRequiredService<IPostgresCsvExporter>();

                IQueryable query =
                    queryEngine.BuildQuery(
                        downloadRequest.specifications,
                        downloadRequest.projection);

                string sql = query.ToQueryString();

                await postgresCsvExporter.ExportAsync(
                    downloadRequest.OutputPath,
                    sql,
                    effectiveToken);
            });
    }

    public Task QueueBatchZipAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class
    {
        return EnqueueBatchZipCoreAsync(
            downloadRequests,
            zipOutputPath,
            completionSource: null,
            cancellationToken);
    }

    public async Task QueueBatchZipAndWaitAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        TaskCompletionSource completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

        await EnqueueBatchZipCoreAsync(
            downloadRequests,
            zipOutputPath,
            completionSource,
            cancellationToken);

        await completionSource.Task.WaitAsync(cancellationToken);
    }

    private async Task EnqueueBatchZipCoreAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        TaskCompletionSource? completionSource,
        CancellationToken cancellationToken) where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(downloadRequests);
        ArgumentException.ThrowIfNullOrWhiteSpace(zipOutputPath);
        cancellationToken.ThrowIfCancellationRequested();

        if (downloadRequests.Count == 0)
        {
            completionSource?.TrySetResult();
            return;
        }

        FileDownloadRequest<TEntity, TProjection>[] requestsSnapshot = [.. downloadRequests];

        await _taskQueue.QueueBackgroundWorkItemAsync(
            async (serviceProvider, token) =>
            {
                string stagingDir = Path.Combine(
                    Path.GetTempPath(),
                    TempBatchSubfolder,
                    Guid.NewGuid().ToString("N"));

                Directory.CreateDirectory(stagingDir);

                try
                {
                    using CancellationTokenSource linkedCts =
                        CancellationTokenSource.CreateLinkedTokenSource(token, cancellationToken);
                    CancellationToken effectiveToken = linkedCts.Token;

                    IQueryEngine<IQueryable> queryEngine =
                        serviceProvider.GetRequiredService<IQueryEngine<IQueryable>>();

                    IPostgresCsvExporter postgresCsvExporter =
                        serviceProvider.GetRequiredService<IPostgresCsvExporter>();

                    List<(string EntryName, string TempCsvPath)> stagedFiles = [];

                    for (int i = 0; i < requestsSnapshot.Length; i++)
                    {
                        effectiveToken.ThrowIfCancellationRequested();

                        FileDownloadRequest<TEntity, TProjection> req = requestsSnapshot[i];
                        string rawFileName = !string.IsNullOrWhiteSpace(req.OutputPath)
                            ? Path.GetFileName(req.OutputPath)
                            : string.Empty;

                        string entryName = !string.IsNullOrWhiteSpace(rawFileName)
                            ? rawFileName
                            : $"export_{i + 1}.csv";

                        string tempCsvPath = Path.Combine(stagingDir, entryName);

                        IQueryable query = queryEngine.BuildQuery(
                            req.specifications,
                            req.projection);

                        string sql = query.ToQueryString();

                        await postgresCsvExporter.ExportAsync(
                            tempCsvPath,
                            sql,
                            effectiveToken);

                        stagedFiles.Add((entryName, tempCsvPath));
                    }

                    string? zipDir = Path.GetDirectoryName(zipOutputPath);

                    if (!string.IsNullOrWhiteSpace(zipDir))
                    {
                        Directory.CreateDirectory(zipDir);
                    }

                    if (File.Exists(zipOutputPath))
                    {
                        File.Delete(zipOutputPath);
                    }

                    await using (FileStream zipStream = new(
                        zipOutputPath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: StreamBufferSize,
                        useAsync: true))
                    {
                        using ZipArchive archive = new(zipStream, ZipArchiveMode.Create, leaveOpen: false);

                        foreach ((string entryName, string tempCsvPath) in stagedFiles)
                        {
                            effectiveToken.ThrowIfCancellationRequested();

                            ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                            await using Stream entryStream = await entry.OpenAsync(effectiveToken);
                            await using FileStream csvStream = new(
                                tempCsvPath,
                                FileMode.Open,
                                FileAccess.Read,
                                FileShare.Read,
                                bufferSize: StreamBufferSize,
                                useAsync: true);

                            await csvStream.CopyToAsync(entryStream, effectiveToken);
                        }
                    }

                    completionSource?.TrySetResult();
                }
                catch (OperationCanceledException ex)
                {
                    TryDeleteFile(zipOutputPath);
                    completionSource?.TrySetCanceled(ex.CancellationToken);
                    throw;
                }
                catch (Exception ex)
                {
                    TryDeleteFile(zipOutputPath);
                    completionSource?.TrySetException(ex);
                    throw;
                }
                finally
                {
                    TryDeleteDirectory(stagingDir);
                }
            });
    }

    private void TryDeleteDirectory(string? directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return;
        }

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string fullDirectoryPath = Path.GetFullPath(directoryPath);
        string relativePath = Path.GetRelativePath(tempRoot, fullDirectoryPath);

        if (string.IsNullOrEmpty(relativePath) ||
            relativePath == "." ||
            Path.IsPathRooted(relativePath) ||
            relativePath.StartsWith("..", StringComparison.Ordinal))
        {
            _logger?.LogWarning(
                "Skipped deleting staging directory '{StagingDirectory}' because it is outside temp root '{TempRoot}'.",
                fullDirectoryPath,
                tempRoot);
            return;
        }

        try
        {
            Directory.Delete(fullDirectoryPath, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger?.LogWarning(
                ex,
                "Failed to delete temporary staging directory '{StagingDirectory}' during cleanup.",
                fullDirectoryPath);
        }
    }

    private void TryDeleteFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return;
        }

        try
        {
            File.Delete(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger?.LogWarning(
                ex,
                "Failed to delete partial output file '{FilePath}' during cleanup.",
                filePath);
        }
    }
}
