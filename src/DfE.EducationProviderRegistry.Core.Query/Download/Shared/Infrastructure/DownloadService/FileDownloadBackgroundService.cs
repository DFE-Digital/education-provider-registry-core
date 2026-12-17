using DfE.Core.Libraries.QueryEngine;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.CsvExporter;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DownloadQueue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService;

public sealed class FileDownloadBackgroundService<TInput> : IFileDownloadBackgroundService<TInput>
{
    private const int StreamBufferSize = 32 * 1024;
    private const string TempBatchSubfolder = "dfe-epr-batch-zip";

    private readonly IBackgroundTaskQueue _taskQueue;
    private readonly ITempFileCleanupHandler _fileCleanupHandler;
    private readonly IBatchZipArchiveBuilder _batchZipArchiveBuilder;

    public FileDownloadBackgroundService(
        IBackgroundTaskQueue taskQueue,
        ITempFileCleanupHandler? fileCleanupHandler = null,
        IBatchZipArchiveBuilder? batchZipArchiveBuilder = null)
    {
        ArgumentNullException.ThrowIfNull(taskQueue);

        _taskQueue = taskQueue;
        _fileCleanupHandler = fileCleanupHandler
            ?? new TempFileCleanupHandler(NullLogger<TempFileCleanupHandler>.Instance);
        _batchZipArchiveBuilder = batchZipArchiveBuilder
            ?? new BatchZipArchiveBuilder(_fileCleanupHandler);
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

                    List<(string EntryName, string SourceFilePath)> stagedEntries = [];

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

                        stagedEntries.Add((entryName, tempCsvPath));
                    }

                    await _batchZipArchiveBuilder.BuildZipAsync(
                        zipOutputPath,
                        stagedEntries,
                        StreamBufferSize,
                        effectiveToken);

                    completionSource?.TrySetResult();
                }
                catch (OperationCanceledException ex)
                {
                    _fileCleanupHandler.TryDeleteFile(zipOutputPath);
                    completionSource?.TrySetCanceled(ex.CancellationToken);
                    throw;
                }
                catch (Exception ex)
                {
                    _fileCleanupHandler.TryDeleteFile(zipOutputPath);
                    completionSource?.TrySetException(ex);
                    throw;
                }
                finally
                {
                    _fileCleanupHandler.TryDeleteTempDirectory(stagingDir);
                }
            }
        );
    }
}
