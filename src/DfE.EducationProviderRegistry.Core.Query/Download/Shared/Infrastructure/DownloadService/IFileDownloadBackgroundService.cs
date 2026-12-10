namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService;

public interface IFileDownloadBackgroundService<TInput>
{
    Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class;

    Task QueueBatchZipAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class;

    Task QueueBatchZipAndWaitAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class;
}
