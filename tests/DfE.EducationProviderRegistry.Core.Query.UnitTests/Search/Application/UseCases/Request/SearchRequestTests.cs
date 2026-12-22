using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Search.Application.UseCases.TestDoubles;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Search.Application.UseCases.Request;

public sealed class SearchRequestTests
{
    [Fact]
    public void Constructor_WithNullSortOrder_ThrowsArgumentNullException()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = [SearchTermTestDouble.Stub()];

        Func<SearchRequest> construct = () =>
            new SearchRequest(searchTerms, null!);

        // act / assert
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(construct);
        Assert.Equal("sortOrder", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullFilterRequests_ThrowsArgumentNullException()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = [SearchTermTestDouble.Stub()];
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        Func<SearchRequest> construct = () =>
            new SearchRequest(
                searchTerms: searchTerms,
                filterRequests: null!,
                sortOrder: sortOrder);

        // act / assert
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(construct);
        Assert.Equal("filterRequests", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithNullSearchTerms_DefaultsToEmptyCollection()
    {
        // arrange
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        // act
        SearchRequest request = new(
            searchTerms: null!,
            sortOrder: sortOrder);

        // assert
        Assert.NotNull(request.SearchTerms);
        Assert.Empty(request.SearchTerms);
        Assert.Same(sortOrder, request.SortOrder);
    }

    [Fact]
    public void Constructor_WithFilterParam_PopulatesFilterRequests()
    {
        // arrange
        List<FilterRequest> filterRequests = [FilterRequestTestDouble.Fake()];
        IReadOnlyCollection<SearchTermRequest> searchTerms = [SearchTermTestDouble.Stub()];
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        // act
        SearchRequest request = new(
            searchTerms: searchTerms,
            filterRequests: filterRequests,
            sortOrder: sortOrder);

        // assert
        Assert.Same(searchTerms, request.SearchTerms);
        Assert.Same(sortOrder, request.SortOrder);
        Assert.NotNull(request.FilterRequests);

        FilterRequest expected = filterRequests[0];
        FilterRequest? actual = request.FilterRequests!
            .FirstOrDefault(fr => fr.FilterName == expected.FilterName);

        Assert.NotNull(actual);
        Assert.Equal(expected.FilterValues.Count, actual!.FilterValues.Count);
        Assert.True(actual.FilterValues.CollectionsMatch(
            expected.FilterValues,
            (expectedValue, actualValue) => Equals(expectedValue, actualValue)));
    }

    [Fact]
    public void Constructor_WithNoFilterParam_HasFilterRequestsNull()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = SearchTermTestDouble.StubSingle();
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        // act
        SearchRequest request = new(
            searchTerms: searchTerms,
            sortOrder: sortOrder);

        // assert
        Assert.Same(searchTerms, request.SearchTerms);
        Assert.Same(sortOrder, request.SortOrder);
        Assert.Null(request.FilterRequests);
    }

    [Fact]
    public void Constructor_WithSetOffsetAndPageSize_AssignsPropertyValues()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = SearchTermTestDouble.StubSingle();
        SortOrder sortOrder = SortOrderTestDouble.Stub();
        const int offset = 10;
        const int pageSize = 25;

        // act
        SearchRequest request = new(
            searchTerms: searchTerms,
            sortOrder: sortOrder,
            offset: offset,
            pageSize: pageSize);

        // assert
        Assert.Equal(offset, request.Offset);
        Assert.Equal(pageSize, request.PageSize);
    }

    [Fact]
    public void Constructor_WithDefaultPaginationValues_AssignsDefaults()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = SearchTermTestDouble.StubSingle();
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        // act
        SearchRequest request = new(
            searchTerms: searchTerms,
            sortOrder: sortOrder);

        // assert
        Assert.Equal(0, request.Offset);
        Assert.Equal(10, request.PageSize);
    }

    [Fact]
    public void Constructor_AssignsSearchTerms()
    {
        // arrange
        IReadOnlyCollection<SearchTermRequest> searchTerms = SearchTermTestDouble.StubMultiple();
        SortOrder sortOrder = SortOrderTestDouble.Stub();

        // act
        SearchRequest request = new(
            searchTerms: searchTerms,
            sortOrder: sortOrder);

        // assert
        Assert.Same(searchTerms, request.SearchTerms);
    }
}
