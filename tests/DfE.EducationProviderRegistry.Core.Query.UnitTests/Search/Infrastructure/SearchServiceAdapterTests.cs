using System.Collections.ObjectModel;
using System.Linq.Expressions;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Facets;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Search.Infrastructure.TestDoubles;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Search.Infrastructure;

public sealed class SearchServiceAdapterTests : IAsyncDisposable
{
    private readonly EducationProviderRegistryDbContext _db;
    private readonly Mock<IQueryEngine<IQueryable>> _queryEngineMock;
    private readonly Mock<ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>>> _searchTermOrchestratorMock;
    private readonly Mock<ISearchFilterExpressionsBuilder<SearchAggregate>> _filterBuilderMock;
    private readonly Mock<IFacetAggregator> _facetAggregatorMock;
    private readonly Mock<IMapper<
        (IReadOnlyList<SearchReadModel> Items, IReadOnlyList<AggregatedFacetResult> Facets, int TotalCount),
        SearchResults<SearchAggregateResults, SearchFacets>>> _resultsMapperMock;
    private readonly Mock<IMapper<ReadOnlyCollection<FilterRequest>, ReadOnlyCollection<SearchFilterRequest>>> _filterMapperMock;
    private readonly Mock<IMapper<IReadOnlyCollection<SearchTermRequest>, IReadOnlyCollection<SearchTerm>>> _termMapperMock;
    private readonly SearchServiceAdapter _sut;

    public SearchServiceAdapterTests()
    {
        DbContextOptions<EducationProviderRegistryDbContext> options =
            new DbContextOptionsBuilder<EducationProviderRegistryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        _db = new EducationProviderRegistryDbContext(options);

        _queryEngineMock = new Mock<IQueryEngine<IQueryable>>();
        _searchTermOrchestratorMock = new Mock<ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>>>();
        _filterBuilderMock = SearchFilterExpressionsBuilderTestDouble.Mock();
        _facetAggregatorMock = FacetAggregatorTestDouble.Mock();
        _resultsMapperMock = ResultsMapperTestDouble.Mock();
        _filterMapperMock = FilterMapperTestDouble.Mock();
        _termMapperMock = new Mock<IMapper<IReadOnlyCollection<SearchTermRequest>, IReadOnlyCollection<SearchTerm>>>();

        // Default wiring so tests that don't override projection still execute the EF pipeline.
        _queryEngineMock
            .Setup(engine => engine.BuildQuery(
                It.IsAny<ISpecification<SearchAggregate>>(),
                It.IsAny<Expression<Func<SearchAggregate, SearchReadModel>>>()))
            .Returns((ISpecification<SearchAggregate> spec, Expression<Func<SearchAggregate, SearchReadModel>> projection) =>
                _db.SearchAggregate
                    .AsNoTracking()
                    .Where(spec.ToExpression())
                    .Select(projection));

        _searchTermOrchestratorMock
            .Setup(orchestrator => orchestrator.Orchestrate(It.IsAny<IEnumerable<SearchTerm>>()))
            .Returns(new AllSpecification<SearchAggregate>());

        _termMapperMock
            .Setup(mapper => mapper.Map(It.IsAny<IReadOnlyCollection<SearchTermRequest>>()))
            .Returns(Array.Empty<SearchTerm>());

        _sut = new SearchServiceAdapter(
            _db,
            _queryEngineMock.Object,
            _searchTermOrchestratorMock.Object,
            _filterBuilderMock.Object,
            _facetAggregatorMock.Object,
            _resultsMapperMock.Object,
            _filterMapperMock.Object,
            _termMapperMock.Object);
    }

    public ValueTask DisposeAsync() => _db.DisposeAsync();

    [Fact]
    public async Task SearchAsync_Throws_WhenRequestIsNull()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _sut.SearchAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_MapsSearchTermsAndFilterRequests()
    {
        // arrange
        SearchServiceAdapterRequest request = CreateRequest();

        // act
        await _sut.SearchAsync(request, CancellationToken.None);

        // verify
        _termMapperMock.Verify(mapper =>
            mapper.Map(request.SearchTerms), Times.Once);

        _searchTermOrchestratorMock.Verify(orchestrator =>
            orchestrator.Orchestrate(It.IsAny<IEnumerable<SearchTerm>>()), Times.Once);

        _filterMapperMock.Verify(mapper =>
            mapper.Map(It.Is<ReadOnlyCollection<FilterRequest>>(col => col.Count == request.SearchFilterRequests.Count)),
            Times.Once);
    }

    [Fact]
    public async Task SearchAsync_AppliesFilterPredicate()
    {
        // arrange
        SearchServiceAdapterRequest request = CreateRequest();

        // act
        await _sut.SearchAsync(request, CancellationToken.None);

        // verify
        _filterBuilderMock.Verify(builder =>
            builder.BuildSearchFilterExpression(It.IsAny<ReadOnlyCollection<SearchFilterRequest>>()),
            Times.Once);
    }

    [Fact]
    public async Task SearchAsync_ProjectsEstablishmentsAndCalculatesFacets()
    {
        // arrange
        _db.SearchAggregate.Add(new SearchAggregate
        {
            SearchAggregateId = 1,
            ProviderId = "100",
            ProviderName = "School A",
            ProviderAddress = "Addr, Town, County, PC",
            ProviderTypeName = "Type",
            ProviderCategory = "SearchAggregate",
            StatusCode = 1,
            GroupStatus = null,
            AcademyCounts = 0
        });
        await _db.SaveChangesAsync(TestContext.Current.CancellationToken);

        SearchServiceAdapterRequest request = CreateRequest(facets: ["Type", "type"]);

        // act
        SearchResults<SearchAggregateResults, SearchFacets> result =
            await _sut.SearchAsync(request, CancellationToken.None);

        // verify
        Assert.NotNull(result);

        _facetAggregatorMock.Verify(aggregator =>
            aggregator.CalculateFacetsAsync(
                It.IsAny<IQueryable<SearchAggregate>>(),
                It.Is<IReadOnlyList<FacetFilterContext>>(contexts => contexts.Count == 1 && contexts[0].Facet == "Type"),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _resultsMapperMock.Verify(mapper =>
            mapper.Map(It.Is<(IReadOnlyList<SearchReadModel> Items, IReadOnlyList<AggregatedFacetResult> Facets, int TotalCount)>(
                projection =>
                    projection.TotalCount == 1 &&
                    projection.Items.Count == 1 &&
                    projection.Items[0].Id == "100" &&
                    projection.Items[0].Name == "School A" &&
                    projection.Items[0].Address == "Addr, Town, County, PC" &&
                    projection.Items[0].TypeName == "Type" &&
                    projection.Items[0].ProviderCategory == "SearchAggregate")),
            Times.Once);
    }

    private static SearchServiceAdapterRequest CreateRequest(
        IList<string>? facets = null,
        IList<FilterRequest>? searchFilterRequests = null,
        int offset = 0,
        int pageSize = 25) =>
        new(
            searchTerms: [new("key", "value")],
            searchFields: ["Name"],
            sortOrdering: new SortOrder("Name", "asc", ["Name"]),
            facets: facets,
            searchFilterRequests: searchFilterRequests,
            offset: offset,
            pageSize: pageSize);

    private sealed class AllSpecification<T> : ISpecification<T>
    {
        public Expression<Func<T, bool>> ToExpression() => _ => true;
        public bool IsSatisfiedBy(T candidate) => true;
    }
}
