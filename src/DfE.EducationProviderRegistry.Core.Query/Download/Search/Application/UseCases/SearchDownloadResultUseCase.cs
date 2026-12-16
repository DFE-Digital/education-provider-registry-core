using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases;

public sealed class SearchDownloadResultUseCase :
    IUseCase<SearchDownloadRequest, UseCaseResponse<SearchDownloadResponse>>
{
    private readonly ILogger<SearchDownloadResultUseCase> _logger;
    private readonly SearchCriteria _searchCriteria;
    private readonly ISearchDownloadRepository _searchDownloadRepository;

    public SearchDownloadResultUseCase(
        ISearchDownloadRepository searchDownloadRepository,
        SearchCriteria searchCriteria,
        ILogger<SearchDownloadResultUseCase> logger)
    {
        ArgumentNullException.ThrowIfNull(searchDownloadRepository);
        ArgumentNullException.ThrowIfNull(searchCriteria);
        ArgumentNullException.ThrowIfNull(logger);

        _searchDownloadRepository = searchDownloadRepository;
        _searchCriteria = searchCriteria;
        _logger = logger;
    }

    public async Task<UseCaseResponse<SearchDownloadResponse>> HandleRequestAsync(
        SearchDownloadRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            DatasetFile? downloadedFile = await
                _searchDownloadRepository
                    .DownloadSearchResultAsync(
                        SearchDownloadRepositoryRequest.Create(
                            searchTerms: request.SearchTerms,
                            _searchCriteria.SearchFields,
                            _searchCriteria.Facets,
                            request.SortOrder,
                            request.FilterRequests),
                        cancellationToken);

            SearchDownloadResponse response = new(downloadedFile);

            return UseCaseResponse<SearchDownloadResponse>.Success(response);
        }
        catch (OperationCanceledException ex)
        {
            const string message = "The search download request was cancelled by the caller.";

            _logger.LogWarning(
                ex,
                "{UseCase} execution cancelled: {Message}",
                nameof(SearchDownloadResultUseCase),
                message);

            return UseCaseResponse<SearchDownloadResponse>.Failure(
                model: new SearchDownloadResponse(downloadedFile: null),
                error: message);
        }
        catch (DownloadException ex)
        {
            const string message = "A domain-specific error occurred during download.";

            _logger.LogError(
                ex,
                "{UseCase} domain-specific error: {Message}",
                nameof(SearchDownloadResultUseCase),
                message);

            return UseCaseResponse<SearchDownloadResponse>.Failure(
                model: new SearchDownloadResponse(downloadedFile: null),
                error: message);
        }
        catch (Exception ex)
        {
            const string message = "An unexpected error occurred while processing the search download request.";

            _logger.LogError(
                ex,
                "{UseCase} unexpected error: {Message}",
                nameof(SearchDownloadResultUseCase),
                message);

            return UseCaseResponse<SearchDownloadResponse>.Failure(
                model: new SearchDownloadResponse(downloadedFile: null),
                error: message);
        }
    }
}
