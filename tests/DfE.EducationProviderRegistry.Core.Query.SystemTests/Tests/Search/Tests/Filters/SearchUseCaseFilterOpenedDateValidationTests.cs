using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Exceptions;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Extensions;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Request;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Tests.Filters;

public sealed class SearchUseCaseFilterOpenedDateValidationTests : UseCaseIntegrationTestBase
{
    private const string SearchTermKey = "term-1";
    private const string OpenedDateFilterKey = "opened_date";

    public SearchUseCaseFilterOpenedDateValidationTests(IServiceProvider testServicesProvider) : base(testServicesProvider)
    {
    }

    protected sealed override void ConfigureApplicationServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSearch(configuration);
    }

    protected sealed override void ConfigureApplicationConfiguration(IConfigurationBuilder builder)
    {

        SearchUseCaseConfigurationBuilder configurationBuilder = SearchUseCaseConfigurationBuilder.Create();

        configurationBuilder
            .AddDefaultSearchTermBehaviour(SearchTermKey)
            .AddFilter(filterKey: OpenedDateFilterKey, targetFilter: "OpenedDateFilter");

        builder.AddInMemoryCollection(configurationBuilder.Build());
    }

    [Fact]
    public async Task Request_Has_ValidationErrors_Returns_Failure_Response_With_Errors()
    {
        // Arrange
        List<object> filterValues = ["1799-01-01", new DateOnly(1799, 02, 02)];

        SearchRequest request =
            SearchRequestBuilder.Create()
                .WithSearchTerm(SearchTermKey, "stub-term")
                .WithFilterRequest(filter: OpenedDateFilterKey, filterValues)
                .Build();

        // Act
        UseCaseResponse<SearchResponse> response =
            await ExecuteUseCase<SearchRequest, SearchResponse>(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.False(response.SuccessfulRequest);

        Assert.NotNull(response.Model);
        Assert.Null(response.Model.SearchProviderResults);
        Assert.Equal(0, response.Model.TotalNumberOfResults);
        Assert.Null(response.Model.FacetedResults);

        Assert.Equal(2, response.Model.ValidationErrors.Count);

        FilterValidationError? lowerValidationError =
            response.Model.ValidationErrors.SingleOrDefault((model) => model.Error == ValidationErrorCode.LowerBeforeMinimum);

        Assert.NotNull(lowerValidationError);
        Assert.Equal(OpenedDateFilterKey, lowerValidationError.FilterName);

        FilterValidationError? upperValidationError =
            response.Model.ValidationErrors.SingleOrDefault((model) => model.Error == ValidationErrorCode.UpperBeforeMinimum);

        Assert.NotNull(upperValidationError);
        Assert.Equal(OpenedDateFilterKey, upperValidationError.FilterName);
    }
}
