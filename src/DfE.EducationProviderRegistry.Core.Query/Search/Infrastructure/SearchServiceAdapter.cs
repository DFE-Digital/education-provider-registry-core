using System.Collections.ObjectModel;
using System.Linq.Expressions;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.DesignPatterns.Specification.Extensions;
using DfE.Core.Libraries.QueryEngine;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Facets;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.EntityFrameworkCore;

namespace DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure;

public sealed class SearchServiceAdapter : ISearchServiceAdapter<SearchAggregateResults, SearchFacets>
{
    private readonly EducationProviderRegistryDbContext _dbContext;
    private readonly IQueryEngine<IQueryable> _queryEngine;
    private readonly ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> _searchTermOrchestrator;
    private readonly ISearchFilterExpressionsBuilder<SearchAggregate> _searchFilterExpressionsBuilder;
    private readonly IFacetAggregator _facetAggregator;
    private readonly IMapper<
        (
            IReadOnlyList<SearchReadModel> Items,
            IReadOnlyList<AggregatedFacetResult> Facets,
            int TotalCount
        ),
        SearchResults<SearchAggregateResults, SearchFacets>> _resultsMapper;

    private readonly IMapper<
        ReadOnlyCollection<FilterRequest>,
        ReadOnlyCollection<SearchFilterRequest>> _filterMapper;

    private readonly IMapper<
        IReadOnlyCollection<SearchTermRequest>,
        IReadOnlyCollection<SearchTerm>> _termMapper;

    public SearchServiceAdapter(
        EducationProviderRegistryDbContext dbContext,
        IQueryEngine<IQueryable> queryEngine,
        ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> searchTermOrchestrator,
        ISearchFilterExpressionsBuilder<SearchAggregate> searchFilterExpressionsBuilder,
        IFacetAggregator facetAggregator,
        IMapper<
            (
                IReadOnlyList<SearchReadModel> Items,
                IReadOnlyList<AggregatedFacetResult> Facets,
                int TotalCount
            ),
            SearchResults<SearchAggregateResults, SearchFacets>> resultsMapper,
        IMapper<
            ReadOnlyCollection<FilterRequest>,
            ReadOnlyCollection<SearchFilterRequest>> filterMapper,
        IMapper<
            IReadOnlyCollection<SearchTermRequest>,
            IReadOnlyCollection<SearchTerm>> termMapper)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(queryEngine);
        ArgumentNullException.ThrowIfNull(searchTermOrchestrator);
        ArgumentNullException.ThrowIfNull(searchFilterExpressionsBuilder);
        ArgumentNullException.ThrowIfNull(facetAggregator);
        ArgumentNullException.ThrowIfNull(resultsMapper);
        ArgumentNullException.ThrowIfNull(filterMapper);
        ArgumentNullException.ThrowIfNull(termMapper);

        _dbContext = dbContext;
        _queryEngine = queryEngine;
        _searchTermOrchestrator = searchTermOrchestrator;
        _searchFilterExpressionsBuilder = searchFilterExpressionsBuilder;
        _facetAggregator = facetAggregator;
        _resultsMapper = resultsMapper;
        _filterMapper = filterMapper;
        _termMapper = termMapper;
    }

    public async Task<SearchResults<SearchAggregateResults, SearchFacets>> SearchAsync(
        SearchServiceAdapterRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyCollection<SearchTerm> searchTerms = _termMapper.Map(request.SearchTerms);
        ISpecification<SearchAggregate> searchSpecification =
            _searchTermOrchestrator.Orchestrate(searchTerms);

        ReadOnlyCollection<SearchFilterRequest> filterRequests =
            _filterMapper.Map(request.SearchFilterRequests.AsReadOnly());

        Expression<Func<SearchAggregate, bool>> filterPredicate =
            _searchFilterExpressionsBuilder.BuildSearchFilterExpression(filterRequests);

        ISpecification<SearchAggregate> combinedSpecification = CombineSpecifications(
            searchSpecification,
            filterPredicate);

        Expression<Func<SearchAggregate, SearchReadModel>> searchProjection =
            searchProvider => new SearchReadModel
            {
                Id = searchProvider.ProviderId,
                Name = searchProvider.ProviderName,
                TypeName = searchProvider.ProviderTypeName,
                Address = searchProvider.ProviderAddress,
                LocalAuthorityName = searchProvider.LocalAuthorityName,
                GroupUid = searchProvider.GroupUid,
                GroupName = searchProvider.GroupName,
                ProviderCategory = searchProvider.ProviderCategory,
                EstablishmentStatusCode = searchProvider.StatusCode,
                GroupStatusCode = searchProvider.GroupStatus,
                AcademyCount = searchProvider.AcademyCounts
            };

        IQueryable<SearchReadModel> projectedSearchQuery =
            _queryEngine.BuildQuery(combinedSpecification, searchProjection)
                .Cast<SearchReadModel>();

        int totalCount = await projectedSearchQuery.CountAsync(cancellationToken);

        IReadOnlyList<FacetFilterContext> facetContexts =
        [
            .. request.Facets
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(facet =>
                    new FacetFilterContext(
                        facet,
                        request.SearchFilterRequests.SingleOrDefault(
                            filter => string.Equals(filter.FilterName, facet, StringComparison.OrdinalIgnoreCase))))
        ];

        IQueryable<SearchAggregate> aggregateFacetQuery =
            _dbContext
                .SearchAggregate
                .AsNoTracking()
                .Where(combinedSpecification.ToExpression());

        IReadOnlyList<AggregatedFacetResult> facets =
            await _facetAggregator.CalculateFacetsAsync(
                aggregateFacetQuery,
                facetContexts,
                cancellationToken);

        List<SearchReadModel> searchResults =
            await projectedSearchQuery
                .OrderByDirection(model => model.Name, request.SortOrdering.Direction)
                .Skip(request.Offset)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

        return _resultsMapper.Map((searchResults, facets, totalCount));
    }

    private static ISpecification<SearchAggregate> CombineSpecifications(
        ISpecification<SearchAggregate>? searchSpecification,
        Expression<Func<SearchAggregate, bool>>? filterPredicate)
    {
        ISpecification<SearchAggregate>? filterSpecification = filterPredicate is not null
            ? new PredicateSpecification<SearchAggregate>(filterPredicate)
            : null;

        return (searchSpecification, filterSpecification) switch
        {
            (not null, not null) => searchSpecification.And(filterSpecification),
            (not null, null) => searchSpecification,
            (null, not null) => filterSpecification,
            (null, null) => new PredicateSpecification<SearchAggregate>(_ => true)
        };
    }

    private sealed class PredicateSpecification<T>(Expression<Func<T, bool>> predicate) : ISpecification<T>
    {
        private readonly Expression<Func<T, bool>> _predicate =
            predicate ?? throw new ArgumentNullException(nameof(predicate));

        public Expression<Func<T, bool>> ToExpression() => _predicate;

        public bool IsSatisfiedBy(T candidate) => _predicate.Compile()(candidate);
    }
}

public sealed record SearchReadModel
{
    // Urn OR GroupId.
    public required string Id { get; init; }

    // SearchAggregate OR Group name.
    public string? Name { get; init; }

    // SearchAggregate OR Group type.
    public string? TypeName { get; init; }

    public string? Address { get; init; }

    public string? LocalAuthorityName { get; init; }

    public string? GroupUid { get; init; }

    public string? GroupName { get; init; }

    // Either "Group" OR "SearchAggregate".
    public string? ProviderCategory { get; init; }

    public int? EstablishmentStatusCode { get; init; }

    public int? GroupStatusCode { get; init; }

    public int? AcademyCount { get; init; }
}

public static class QueryableExtensions
{
    public static IOrderedQueryable<T> OrderByDirection<T, TKey>(
        this IQueryable<T> query,
        Expression<Func<T, TKey>> keySelector,
        SortDirection sortDirection)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(keySelector);

        return sortDirection == SortDirection.Descending
            ? query.OrderByDescending(keySelector)
            : query.OrderBy(keySelector);
    }
}
