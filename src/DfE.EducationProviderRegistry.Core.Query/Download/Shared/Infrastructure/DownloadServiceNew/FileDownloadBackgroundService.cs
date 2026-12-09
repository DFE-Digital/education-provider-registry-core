using System.IO.Compression;
using DfE.Core.Libraries.QueryEngine;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew.CsvExporter;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew.DownloadQueue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew;

public sealed class FileDownloadBackgroundService<TInput> : IFileDownloadBackgroundService<TInput>
{
    private readonly IBackgroundTaskQueue _taskQueue;

    public FileDownloadBackgroundService(IBackgroundTaskQueue taskQueue)
    {
        ArgumentNullException.ThrowIfNull(taskQueue);
        _taskQueue = taskQueue;
    }

    public async Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(downloadRequest);

        await _taskQueue.QueueBackgroundWorkItemAsync(
            async (serviceProvider, token) =>
            {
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
                    token);
            });
    }

    public async Task QueueBatchZipAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(downloadRequests);
        ArgumentException.ThrowIfNullOrWhiteSpace(zipOutputPath);

        if (downloadRequests.Count == 0)
        {
            return;
        }

        FileDownloadRequest<TEntity, TProjection>[] requestsSnapshot = [.. downloadRequests];

        await _taskQueue.QueueBackgroundWorkItemAsync(
            async (serviceProvider, token) =>
            {
                IQueryEngine<IQueryable> queryEngine =
                    serviceProvider.GetRequiredService<IQueryEngine<IQueryable>>();

                IPostgresCsvExporter postgresCsvExporter =
                    serviceProvider.GetRequiredService<IPostgresCsvExporter>();

                string stagingDir = Path.Combine(
                    Path.GetTempPath(),
                    "dfe-epr-batch-zip",
                    Guid.NewGuid().ToString("N"));

                Directory.CreateDirectory(stagingDir);

                try
                {
                    List<(string EntryName, string TempCsvPath)> stagedFiles = [];

                    for (int i = 0; i < requestsSnapshot.Length; i++)
                    {
                        token.ThrowIfCancellationRequested();

                        FileDownloadRequest<TEntity, TProjection> req = requestsSnapshot[i];
                        string entryName = !string.IsNullOrWhiteSpace(req.OutputPath)
                            ? Path.GetFileName(req.OutputPath)
                            : $"export_{i + 1}.csv";

                        string tempCsvPath = Path.Combine(stagingDir, entryName);

                        IQueryable query = queryEngine.BuildQuery(
                            req.specifications,
                            req.projection);

                        string sql = query.ToQueryString();

                        await postgresCsvExporter.ExportAsync(
                            tempCsvPath,
                            sql,
                            token);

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

                    await using FileStream zipStream = new(
                        zipOutputPath,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 32 * 1024,
                        useAsync: true);

                    using ZipArchive archive = new(zipStream, ZipArchiveMode.Create, leaveOpen: false);

                    foreach ((string entryName, string tempCsvPath) in stagedFiles)
                    {
                        token.ThrowIfCancellationRequested();

                        ZipArchiveEntry entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                        await using Stream entryStream = await entry.OpenAsync(token);
                        await using FileStream csvStream = new(
                            tempCsvPath,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.Read,
                            bufferSize: 32 * 1024,
                            useAsync: true);

                        await csvStream.CopyToAsync(entryStream, token);
                    }
                }
                finally
                {
                    if (Directory.Exists(stagingDir))
                    {
                        Directory.Delete(stagingDir, recursive: true);
                    }
                }
            });
    }
}
