using System.Collections.ObjectModel;
using System.Linq.Expressions;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.DataTransferObjects;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering;
using DfE.EducationProviderRegistry.Core.Query.Shared.Specifications.Helpers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure;

public sealed class SearchDownloadRepository : ISearchDownloadRepository
{
    private readonly IZipExporter<SearchAggregate> _zipExportService;
    private readonly IMapper<
        IReadOnlyCollection<SearchTermRequest>,
        IReadOnlyCollection<SearchTerm>> _termMapper;
    private readonly ISpecificationOrchestrator<
        SearchAggregate, IEnumerable<SearchTerm>> _searchTermOrchestrator;
    private readonly IMapper<
        ReadOnlyCollection<FilterRequest>,
        ReadOnlyCollection<SearchFilterRequest>> _filterMapper;
    private readonly ISearchFilterExpressionsBuilder<SearchAggregate> _searchFilterExpressionsBuilder;
    private readonly SearchDownloadOptions _downloadOptions;

    public SearchDownloadRepository(
        IZipExporter<SearchAggregate> zipExportService,
        IMapper<
            IReadOnlyCollection<SearchTermRequest>,
            IReadOnlyCollection<SearchTerm>> termMapper,
        ISpecificationOrchestrator<SearchAggregate, IEnumerable<SearchTerm>> searchTermOrchestrator,
        IMapper<
            ReadOnlyCollection<FilterRequest>,
            ReadOnlyCollection<SearchFilterRequest>> filterMapper,
        ISearchFilterExpressionsBuilder<SearchAggregate> searchFilterExpressionsBuilder,
        IOptions<SearchDownloadOptions> downloadOptions)
    {
        ArgumentNullException.ThrowIfNull(zipExportService);
        ArgumentNullException.ThrowIfNull(termMapper);
        ArgumentNullException.ThrowIfNull(searchTermOrchestrator);
        ArgumentNullException.ThrowIfNull(filterMapper);
        ArgumentNullException.ThrowIfNull(searchFilterExpressionsBuilder);
        ArgumentNullException.ThrowIfNull(downloadOptions);

        _zipExportService = zipExportService;
        _termMapper = termMapper;
        _searchTermOrchestrator = searchTermOrchestrator;
        _filterMapper = filterMapper;
        _searchFilterExpressionsBuilder = searchFilterExpressionsBuilder;
        _downloadOptions = downloadOptions.Value;

        ArgumentException.ThrowIfNullOrWhiteSpace(_downloadOptions.FileDownloadProfileKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(_downloadOptions.TempSubfolderName);
    }

    public async Task<DatasetFile?> DownloadSearchResultAsync(
        SearchDownloadRepositoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        IReadOnlyCollection<SearchTerm> searchTerms =
            _termMapper.Map(request.SearchTerms);

        ISpecification<SearchAggregate> searchSpecification =
            _searchTermOrchestrator.Orchestrate(searchTerms);

        ReadOnlyCollection<FilterRequest> filterRequests =
            request.SearchFilterRequests is not null
                ? new ReadOnlyCollection<FilterRequest>(
                    [.. request.SearchFilterRequests])
                : new ReadOnlyCollection<FilterRequest>([]);

        ReadOnlyCollection<SearchFilterRequest> mappedFilters =
            _filterMapper.Map(filterRequests);

        Expression<Func<SearchAggregate, bool>>? filterPredicate =
            _searchFilterExpressionsBuilder
                .BuildSearchFilterExpression(mappedFilters);

        ISpecification<SearchAggregate> combinedSpecification =
            searchSpecification
                .CombineSpecifications<SearchAggregate>(filterPredicate);

        DateTime downloadTimestamp = DateTime.Now;
        string archiveBaseName = $"Establishment_Results_{downloadTimestamp:yyyyMMdd_HHmmss}";
        string csvFileName = $"{archiveBaseName}.csv";

        FileBatchItem<SearchAggregate>[] items =
        [
            new FileBatchItem<SearchAggregate>(
                FileNameKey: _downloadOptions.FileDownloadProfileKey,
                CsvFileName: csvFileName,
                SpecificationOverride: combinedSpecification)
        ];

        return await _zipExportService
            .ExportFileBatchToZipAsync<SearchAggregateDto>(
                _downloadOptions.TempSubfolderName,
                archiveBaseName,
                items,
                cancellationToken);
    }
}
