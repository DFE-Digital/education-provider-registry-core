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
        _taskQueue = taskQueue;
    }

    public async Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class
    {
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

                await postgresCsvExporter.ExportAsync(
                    downloadRequest.OutputPath,
                    query.ToQueryString(),
                    token);
            });
    }
}
