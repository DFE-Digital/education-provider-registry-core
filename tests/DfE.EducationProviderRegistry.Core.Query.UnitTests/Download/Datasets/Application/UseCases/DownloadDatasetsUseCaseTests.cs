using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Filter;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Sort;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using Microsoft.Extensions.Logging;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Application.UseCases;

public sealed class SearchDownloadResultUseCaseTests
{
    private static SearchCriteria CreateSearchCriteria() =>
        new()
        {
            SearchFields = ["Name", "ProviderId"],
            Facets = ["ProviderTypeName"],
            Filters = []
        };

    private static SearchDownloadRequest CreateRequest(
        IList<FilterRequest>? filterRequests = null) =>
        new(
            searchTerms: [new SearchTermRequest("key", "value")],
            filterRequests: filterRequests ?? [],
            sortOrder: new SortOrder("Name", "Asc", ["Name"]));

    [Fact]
    public void Constructor_NullRepository_ThrowsArgumentNullException()
    {
        SearchCriteria criteria = CreateSearchCriteria();
        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchDownloadResultUseCase(null!, criteria, logger.Object));

        Assert.Equal("searchDownloadRepository", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullSearchCriteria_ThrowsArgumentNullException()
    {
        Mock<ISearchDownloadRepository> repository = new();
        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchDownloadResultUseCase(repository.Object, null!, logger.Object));

        Assert.Equal("searchCriteria", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        Mock<ISearchDownloadRepository> repository = new();
        SearchCriteria criteria = CreateSearchCriteria();

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new SearchDownloadResultUseCase(repository.Object, criteria, null!));

        Assert.Equal("logger", exception.ParamName);
    }

    [Fact]
    public async Task HandleRequestAsync_ValidRequest_InvokesRepositoryAndReturnsSuccess()
    {
        // arrange
        using MemoryStream expectedStream = new([1, 2, 3]);
        DatasetFile expected = new("search-results.csv", "text/csv", "csv", 3, expectedStream);

        SearchCriteria criteria = CreateSearchCriteria();
        SearchDownloadRequest request = CreateRequest();

        SearchDownloadRepositoryRequest? capturedRequest = null;
        Mock<ISearchDownloadRepository> repository = new();
        repository
            .Setup(repo => repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()))
            .Callback<SearchDownloadRepositoryRequest, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(expected);

        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(request, TestContext.Current.CancellationToken);

        // verify
        Assert.NotNull(capturedRequest);
        Assert.Equal(request.SearchTerms, capturedRequest!.SearchTerms);
        Assert.Equal(criteria.SearchFields, capturedRequest.SearchFields);
        Assert.Equal(criteria.Facets, capturedRequest.Facets);

        repository.Verify(repo =>
            repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        logger.VerifyNoErrors();

        // assert
        Assert.True(response.SuccessfulRequest);
        Assert.NotNull(response.Model.DownloadedFile);
        Assert.Equal(expected.Filename, response.Model.DownloadedFile.Filename);
        Assert.Equal(expected.DataType, response.Model.DownloadedFile.DataType);
        Assert.Equal(expected.DataFormat, response.Model.DownloadedFile.DataFormat);
        Assert.Equal(expected.FileSize, response.Model.DownloadedFile.FileSize);
        Assert.NotNull(response.Model.DownloadedFile.FileStream);
    }

    [Fact]
    public async Task HandleRequestAsync_NullRequest_ReturnsUnexpectedErrorFailure()
    {
        // arrange
        SearchCriteria criteria = CreateSearchCriteria();
        Mock<ISearchDownloadRepository> repository = new();
        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(null!, TestContext.Current.CancellationToken);

        // verify
        repository.Verify(repo =>
            repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        logger.VerifyErrorContains("SearchDownloadResultUseCase unexpected error");
        logger.VerifyErrorContains("An unexpected error occurred while processing the search download request.");

        // assert
        Assert.False(response.SuccessfulRequest);
        Assert.Null(response.Model.DownloadedFile);
        Assert.Equal(
            "An unexpected error occurred while processing the search download request.",
            response.ErrorMessage);
    }

    [Fact]
    public async Task HandleRequestAsync_RepositoryThrowsOperationCanceledException_ReturnsCancelledFailure()
    {
        // arrange
        SearchCriteria criteria = CreateSearchCriteria();
        SearchDownloadRequest request = CreateRequest();

        Mock<ISearchDownloadRepository> repository = new();
        repository
            .Setup(repo => repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(request, TestContext.Current.CancellationToken);

        // verify
        logger.VerifyWarningContains("SearchDownloadResultUseCase execution cancelled");
        logger.VerifyWarningContains("The search download request was cancelled by the caller.");

        // assert
        Assert.False(response.SuccessfulRequest);
        Assert.Null(response.Model.DownloadedFile);
        Assert.Equal("The search download request was cancelled by the caller.", response.ErrorMessage);
    }

    [Fact]
    public async Task HandleRequestAsync_RepositoryThrowsDownloadException_ReturnsDomainErrorFailure()
    {
        // arrange
        SearchCriteria criteria = CreateSearchCriteria();
        SearchDownloadRequest request = CreateRequest();

        Mock<ISearchDownloadRepository> repository = new();
        repository
            .Setup(repo => repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DownloadException("boom"));

        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(request, TestContext.Current.CancellationToken);

        // verify
        logger.VerifyErrorContains("SearchDownloadResultUseCase domain-specific error");
        logger.VerifyErrorContains("A domain-specific error occurred during download.");

        // assert
        Assert.False(response.SuccessfulRequest);
        Assert.Null(response.Model.DownloadedFile);
        Assert.Equal("A domain-specific error occurred during download.", response.ErrorMessage);
    }

    [Fact]
    public async Task HandleRequestAsync_RepositoryThrowsUnexpectedException_ReturnsUnexpectedErrorFailure()
    {
        // arrange
        SearchCriteria criteria = CreateSearchCriteria();
        SearchDownloadRequest request = CreateRequest();

        Mock<ISearchDownloadRepository> repository = new();
        repository
            .Setup(repo => repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ApplicationException("boom"));

        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(request, TestContext.Current.CancellationToken);

        // verify
        logger.VerifyErrorContains("SearchDownloadResultUseCase unexpected error");
        logger.VerifyErrorContains("An unexpected error occurred while processing the search download request.");

        // assert
        Assert.False(response.SuccessfulRequest);
        Assert.Null(response.Model.DownloadedFile);
        Assert.Equal(
            "An unexpected error occurred while processing the search download request.",
            response.ErrorMessage);
    }

    [Fact]
    public async Task HandleRequestAsync_NoDatasetFound_ReturnsSuccessWithNullDownloadedFile()
    {
        // arrange
        SearchCriteria criteria = CreateSearchCriteria();
        SearchDownloadRequest request = CreateRequest();

        Mock<ISearchDownloadRepository> repository = new();
        repository
            .Setup(repo => repo.DownloadSearchResultAsync(
                It.IsAny<SearchDownloadRepositoryRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((DatasetFile?)null);

        Mock<ILogger<SearchDownloadResultUseCase>> logger =
            MockTestDouble.Default<ILogger<SearchDownloadResultUseCase>>(MockBehavior.Loose);

        SearchDownloadResultUseCase sut = new(repository.Object, criteria, logger.Object);

        // act
        UseCaseResponse<SearchDownloadResponse> response =
            await sut.HandleRequestAsync(request, TestContext.Current.CancellationToken);

        // verify
        logger.VerifyNoErrors();

        // assert
        Assert.True(response.SuccessfulRequest);
        Assert.Null(response.Model.DownloadedFile);
    }
}
