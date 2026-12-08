namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;

public interface ISearchDownloadRepository
{
    Task DownloadSearchResultAsync(
        SearchDownloadRepositoryRequest request,
        CancellationToken cancellationToken = default);
}
