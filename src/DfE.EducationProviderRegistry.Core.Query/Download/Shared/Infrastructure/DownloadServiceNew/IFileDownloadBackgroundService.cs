namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew;

public interface IFileDownloadBackgroundService<TInput>
{
    Task QueueAsync<TEntity, TProjection>(
        FileDownloadRequest<TEntity, TProjection> downloadRequest,
        CancellationToken cancellationToken) where TEntity : class;
}
