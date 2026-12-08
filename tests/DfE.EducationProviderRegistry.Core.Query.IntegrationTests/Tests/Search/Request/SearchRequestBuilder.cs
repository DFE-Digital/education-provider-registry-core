using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;

namespace DfE.EducationProviderRegistry.Core.Query.IntegrationTests.Tests.Search.Request;

internal sealed class SearchRequestBuilder
{
    private const string DefaultSortField = "UNDEFINED";

    private int _offset;
    private IList<FilterRequest>? _filterRequests;
    private readonly IList<SearchTermRequest> _searchTerms = [];

    private SortOrder _sortOrder =
        new(
            sortField: DefaultSortField,
            sortDirection: "asc",
            validSortFields: [DefaultSortField]);

    public SearchRequestBuilder WithSearchTerms((string key, string term)[] values)
    {
        foreach ((string key, string term) in values)
        {
            WithSearchTerm(key, term);
        }

        return this;
    }

    public SearchRequestBuilder WithSearchTerm((string key, string term) value) => WithSearchTerm(value.key, value.term);

    public SearchRequestBuilder WithSearchTerm(string key, string term)
    {
        _searchTerms.Add(new(key, term));
        return this;
    }

    public SearchRequestBuilder WithOffset(int offset)
    {
        _offset = offset;
        return this;
    }

    public SearchRequestBuilder WithFilterRequest(string filter, IList<object> filterValues)
    {
        _filterRequests ??= [];
        _filterRequests.Add(
            new FilterRequest(filter, filterValues));
        return this;
    }

    public SearchRequestBuilder WithSortDirection(string direction)
    {
        _sortOrder =
            new(
                DefaultSortField,
                sortDirection: direction,
                validSortFields: [DefaultSortField]);

        return this;
    }

    public SearchDownloadRequest Build()
    {
        return _filterRequests is null
            ? new SearchRequest(
                _searchTerms.AsReadOnly(),
                sortOrder: _sortOrder,
                offset: _offset)
            : new SearchRequest(
                _searchTerms.AsReadOnly(),
                filterRequests: _filterRequests,
                sortOrder: _sortOrder,
                offset: _offset);
    }

    public static SearchRequestBuilder Create() => new();
}
