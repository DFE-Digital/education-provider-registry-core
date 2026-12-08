using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;

public sealed class SearchDownloadRepositoryRequest
{
    public IReadOnlyCollection<SearchTermRequest> SearchTerms { get; }
    public IList<string> SearchFields { get; }
    public IList<string> Facets { get; }
    public IList<FilterRequest> SearchFilterRequests { get; }
    public SortOrder SortOrdering { get; }

    public SearchDownloadRepositoryRequest(
        IReadOnlyCollection<SearchTermRequest> searchTerms,
        IList<string> searchFields,
        SortOrder sortOrdering,
        IList<string>? facets = null,
        IList<FilterRequest>? searchFilterRequests = null)
    {
        SearchFields = searchFields?.Count > 0
            ? searchFields
            : throw new ArgumentException(
                $"A valid {nameof(searchFields)} argument must be provided.", nameof(searchFields));

        SearchTerms = searchTerms;
        SortOrdering = sortOrdering;
        Facets = facets ?? [];
        SearchFilterRequests = searchFilterRequests ?? [];
    }

    public static SearchDownloadRepositoryRequest Create(
        IReadOnlyCollection<SearchTermRequest> searchTerms,
        IList<string> searchFields,
        IList<string> facets,
        SortOrder sortOrdering,
        IList<FilterRequest>? searchFilterRequests = null)
            => new(searchTerms, searchFields, sortOrdering, facets, searchFilterRequests);
}
