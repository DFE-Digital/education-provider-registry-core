using DfE.EducationProviderRegistry.Core.Query.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Facets.Providers;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Search.Infrastructure.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Search;

public sealed class CompositionRootTests
{
    [Fact]
    public void CompositionRoot_Registers_FacetResultProviders()
    {
        // arrange
        IServiceProvider provider =
            ServiceProviderBuilder.BuildServiceProvider();

        using IServiceScope scope = provider.CreateScope();

        // act
        IReadOnlyDictionary<string, IFacetResultProvider> facetResultProviders =
            scope.ServiceProvider
                .GetRequiredService<IReadOnlyDictionary<string, IFacetResultProvider>>();

        // assert
        Assert.IsType<ScalarFacetResultProvider>(
            facetResultProviders["boarding"]);

        Assert.IsType<CollectionFacetResultProvider>(
            facetResultProviders["sen"]);
    }

    [Fact]
    public void CompositionRoot_Registers_SearchServiceAdapter()
    {
        // arrange
        IServiceProvider provider =
            ServiceProviderBuilder.BuildServiceProvider();

        using IServiceScope scope = provider.CreateScope();

        // act
        ISearchServiceAdapter<SearchAggregateResults, SearchFacets> adapter =
            scope.ServiceProvider.GetRequiredService<
                ISearchServiceAdapter<SearchAggregateResults, SearchFacets>>();

        // assert
        Assert.IsType<SearchServiceAdapter>(adapter);
    }
}
