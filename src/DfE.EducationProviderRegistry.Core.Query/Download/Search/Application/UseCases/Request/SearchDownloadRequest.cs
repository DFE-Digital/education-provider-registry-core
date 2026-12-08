using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;

public sealed class SearchDownloadRequest : IUseCaseRequest<UseCaseResponse<SearchDownloadResponse>>
{
    public SearchDownloadRequest(
        IReadOnlyCollection<SearchTermRequest> searchTerms,
        SortOrder sortOrder)
    {
        SearchTerms = searchTerms ?? [];
        SortOrder = sortOrder ??
            throw new ArgumentNullException(nameof(sortOrder));
    }

    public SearchDownloadRequest(
        IReadOnlyCollection<SearchTermRequest> searchTerms,
        IList<FilterRequest> filterRequests,
        SortOrder sortOrder) : this(searchTerms, sortOrder)
    {
        FilterRequests = filterRequests ??
            throw new ArgumentNullException(nameof(filterRequests));
    }

    public IReadOnlyCollection<SearchTermRequest> SearchTerms { get; }

    public IList<FilterRequest>? FilterRequests { get; }

    public SortOrder SortOrder { get; }
}

