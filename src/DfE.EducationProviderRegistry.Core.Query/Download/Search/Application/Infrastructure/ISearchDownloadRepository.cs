using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;

public interface ISearchDownloadRepository
{
    Task<DatasetFile?> DownloadSearchResultAsync(
        SearchDownloadRepositoryRequest request,
        CancellationToken cancellationToken = default);
}
