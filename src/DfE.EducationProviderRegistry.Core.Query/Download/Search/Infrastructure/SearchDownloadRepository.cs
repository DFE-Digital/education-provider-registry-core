using System.Collections.ObjectModel;
using System.Linq.Expressions;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.DesignPatterns.Specification.Extensions;
using DfE.Core.Libraries.QueryEngine;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure;

public sealed class SearchDownloadRepository : ISearchDownloadRepository
{
    private const string ExportProfileKey = "AllEstablishmentsDownload";
    private readonly IFileDownloadBackgroundService<SearchAggregate> _fileDownloadBackgroundService;
    private readonly IMapper<
            IReadOnlyCollection<SearchTermRequest>,
            IReadOnlyCollection<SearchTerm>> _termMapper;
    private readonly IOptionsSnapshot<ConfiguredSpecificationProfile> _configuredSpecificationProfile;
    private readonly ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> _searchTermOrchestrator;
    private readonly IMapper<
            ReadOnlyCollection<FilterRequest>,
            ReadOnlyCollection<SearchFilterRequest>> _filterMapper;
    private readonly ISearchFilterExpressionsBuilder<SearchAggregate> _searchFilterExpressionsBuilder;

    public SearchDownloadRepository(
        IQueryEngine<IQueryable> queryEngine,
        IFileDownloadBackgroundService<SearchAggregate> fileDownloadBackgroundService,
        IMapper<
            IReadOnlyCollection<SearchTermRequest>,
            IReadOnlyCollection<SearchTerm>> termMapper,
        IOptionsSnapshot<ConfiguredSpecificationProfile> configuredSpecificationProfile,
        ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> searchTermOrchestrator,
        IMapper<
            ReadOnlyCollection<FilterRequest>,
            ReadOnlyCollection<SearchFilterRequest>> filterMapper,
        ISearchFilterExpressionsBuilder<SearchAggregate> searchFilterExpressionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(fileDownloadBackgroundService);
        ArgumentNullException.ThrowIfNull(termMapper);
        ArgumentNullException.ThrowIfNull(configuredSpecificationProfile);
        ArgumentNullException.ThrowIfNull(searchTermOrchestrator);
        ArgumentNullException.ThrowIfNull(filterMapper);
        ArgumentNullException.ThrowIfNull(searchFilterExpressionsBuilder);

        _fileDownloadBackgroundService = fileDownloadBackgroundService;
        _termMapper = termMapper;
        _configuredSpecificationProfile = configuredSpecificationProfile;
        _searchTermOrchestrator = searchTermOrchestrator;
        _filterMapper = filterMapper;
        _searchFilterExpressionsBuilder = searchFilterExpressionsBuilder;
    }

    public async Task DownloadSearchResultAsync(
        SearchDownloadRepositoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        ConfiguredSpecificationProfile exportProfile =
            _configuredSpecificationProfile.Get(ExportProfileKey);

        if (exportProfile.SelectedColumns.Count == 0 &&
            exportProfile.Groups.Count == 0)
        {
            throw new InvalidOperationException(
                $"Export profile '{ExportProfileKey}' was not found or is empty in configuration.");
        }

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

        string outputPath = $"export_output_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

        if (exportProfile.SelectedColumns is null ||
            exportProfile.SelectedColumns.Count == 0)
        {
            throw new InvalidOperationException(
                $"Export profile '{ExportProfileKey}' does not define any SelectedColumns.");
        }

        IReadOnlyCollection<string> columns = [.. exportProfile.SelectedColumns];

        Expression<Func<SearchAggregate, SearchAggregateDto>> searchProjection =
            ConfiguredProjectionExpressionBuilder
                .BuildDynamicProjection<SearchAggregate, SearchAggregateDto>(columns);

        FileDownloadRequest<SearchAggregate, SearchAggregateDto> fileDownloadRequest =
            new(combinedSpecification, searchProjection, outputPath);

        await _fileDownloadBackgroundService
            .QueueAsync(fileDownloadRequest, cancellationToken);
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

    public sealed class SearchAggregateDto
    {
        public long SearchAggregateId { get; set; }
        public int? AcademyCounts { get; set; }
        public string? CompaniesHouseNumber { get; set; }
        public string? County { get; set; }
        public string? DfeNumber { get; set; }
        public string? EstablishmentStatus { get; set; }
        public string? GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? GroupStatus { get; set; }
        public string? GroupUid { get; set; }
        public int? LaEstab { get; set; }
        public string? LocalAuthorityName { get; set; }
        public string? Postcode { get; set; }
        public string? ProviderAddress { get; set; }
        public string? ProviderCategory { get; set; }
        public long? ProviderId { get; set; }
        public string? ProviderName { get; set; }
        public int? ProviderTypeId { get; set; }
        public string? ProviderTypeName { get; set; }
        public string? Town { get; set; }
        public string? UkProviderReferenceNumber { get; set; }
    }
}
