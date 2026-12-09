namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew;

public interface IFileDownloadBackgroundService<TInput>
{
    Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class;

    Task QueueBatchZipAsync<TEntity, TProjection>(
        IReadOnlyCollection<FileDownloadRequest<TEntity, TProjection>> downloadRequests,
        string zipOutputPath,
        CancellationToken cancellationToken) where TEntity : class;
}
