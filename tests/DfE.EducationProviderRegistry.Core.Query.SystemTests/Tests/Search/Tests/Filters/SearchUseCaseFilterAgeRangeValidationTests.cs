using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Exceptions;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Extensions;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Request;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Tests.Filters;

public sealed class SearchUseCaseFilterAgeRangeValidationTests : UseCaseIntegrationTestBase
{
    private const string SearchTermKey = "term-1";
    private const string AgeRangeFilterKey = "age_range";

    public SearchUseCaseFilterAgeRangeValidationTests(IServiceProvider testServicesProvider) : base(testServicesProvider)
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
            .AddFilter(filterKey: AgeRangeFilterKey, targetFilter: "AgeRangeFilter");

        builder.AddInMemoryCollection(configurationBuilder.Build());
    }

    [Fact]
    public async Task Request_Has_ValidationErrors_Returns_Failure_Response_With_Errors()
    {
        // Arrange
        List<object> filterValues = [-1, 999];

        SearchRequest request =
            SearchRequestBuilder.Create()
                .WithSearchTerm(SearchTermKey, "stub-term")
                .WithFilterRequest(filter: AgeRangeFilterKey, filterValues)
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
        Assert.Equal(AgeRangeFilterKey, lowerValidationError.FilterName);

        FilterValidationError? upperValidationError =
            response.Model.ValidationErrors.SingleOrDefault((model) => model.Error == ValidationErrorCode.UpperAfterMaximum);

        Assert.NotNull(upperValidationError);
        Assert.Equal(AgeRangeFilterKey, upperValidationError.FilterName);
    }
}
