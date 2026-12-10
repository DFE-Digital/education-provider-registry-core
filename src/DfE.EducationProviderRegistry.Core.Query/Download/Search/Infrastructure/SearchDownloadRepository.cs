using System.Collections.ObjectModel;
using System.Linq.Expressions;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.DesignPatterns.Specification.Extensions;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.DataTransferObjects;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure;

public sealed class SearchDownloadRepository : ISearchDownloadRepository
{
    private const string ExportProfileKey = "AllEstablishmentsDownload";
    private const string TempSubfolderName = "dfe-epr-search-downloads";

    private readonly IZipExportService<SearchAggregate> _zipExportService;
    private readonly IMapper<
        IReadOnlyCollection<SearchTermRequest>,
        IReadOnlyCollection<SearchTerm>> _termMapper;
    private readonly ISpecificationOrchestrator<
        SearchAggregate, IEnumerable<SearchTerm>> _searchTermOrchestrator;
    private readonly IMapper<
        ReadOnlyCollection<FilterRequest>,
        ReadOnlyCollection<SearchFilterRequest>> _filterMapper;
    private readonly ISearchFilterExpressionsBuilder<SearchAggregate> _searchFilterExpressionsBuilder;

    public SearchDownloadRepository(
        IZipExportService<SearchAggregate> zipExportService,
        IMapper<
            IReadOnlyCollection<SearchTermRequest>,
            IReadOnlyCollection<SearchTerm>> termMapper,
        ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> searchTermOrchestrator,
        IMapper<
            ReadOnlyCollection<FilterRequest>,
            ReadOnlyCollection<SearchFilterRequest>> filterMapper,
        ISearchFilterExpressionsBuilder<SearchAggregate> searchFilterExpressionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(zipExportService);
        ArgumentNullException.ThrowIfNull(termMapper);
        ArgumentNullException.ThrowIfNull(searchTermOrchestrator);
        ArgumentNullException.ThrowIfNull(filterMapper);
        ArgumentNullException.ThrowIfNull(searchFilterExpressionsBuilder);

        _zipExportService = zipExportService;
        _termMapper = termMapper;
        _searchTermOrchestrator = searchTermOrchestrator;
        _filterMapper = filterMapper;
        _searchFilterExpressionsBuilder = searchFilterExpressionsBuilder;
    }

    public async Task<DatasetFile?> DownloadSearchResultAsync(
        SearchDownloadRepositoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyCollection<SearchTerm> searchTerms = _termMapper.Map(request.SearchTerms);
        ISpecification<SearchAggregate> searchSpecification =
            _searchTermOrchestrator.Orchestrate(searchTerms);

        ReadOnlyCollection<FilterRequest> filterRequests =
            request.SearchFilterRequests is not null
                ? new ReadOnlyCollection<FilterRequest>([.. request.SearchFilterRequests])
                : new ReadOnlyCollection<FilterRequest>([]);

        ReadOnlyCollection<SearchFilterRequest> mappedFilters =
            _filterMapper.Map(filterRequests);

        Expression<Func<SearchAggregate, bool>>? filterPredicate =
            _searchFilterExpressionsBuilder.BuildSearchFilterExpression(mappedFilters);

        ISpecification<SearchAggregate> combinedSpecification =
            CombineSpecifications(searchSpecification, filterPredicate);

        DateTime downloadTimestamp = DateTime.Now;
        string archiveBaseName = $"Establishment_Results_{downloadTimestamp:yyyyMMdd_HHmmss}";
        string csvFileName = $"{archiveBaseName}.csv";

        (string, string, ISpecification<SearchAggregate>?)[] items =
        [
            (ExportProfileKey, csvFileName, combinedSpecification)
        ];

        return await _zipExportService.ExportProfileBatchToZipAsync<SearchAggregateDto>(
            TempSubfolderName,
            archiveBaseName,
            items,
            cancellationToken);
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
