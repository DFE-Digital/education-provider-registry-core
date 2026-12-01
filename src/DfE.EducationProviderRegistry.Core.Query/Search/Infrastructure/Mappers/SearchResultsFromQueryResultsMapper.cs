using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Establishment;
using DfE.EducationProviderRegistry.Core.Query.Search.Application.Models.Search;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Facets;
using DfE.EducationProviderRegistry.Core.Query.Shared;

namespace DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Mappers;

internal sealed class SearchResultsFromQueryResultsMapper
    : IMapper<
        (
            IReadOnlyList<SearchReadModel> Results,
            IReadOnlyList<AggregatedFacetResult> Facets,
            int TotalCount
        ),
        SearchResults<SearchAggregateResults, SearchFacets>>
{
    public SearchResults<SearchAggregateResults, SearchFacets> Map(
        (
            IReadOnlyList<SearchReadModel> Results,
            IReadOnlyList<AggregatedFacetResult> Facets,
            int TotalCount
        ) context)
    {
        ArgumentNullException.ThrowIfNull(context.Results, nameof(context));
        ArgumentNullException.ThrowIfNull(context.Facets, nameof(context));

        SearchAggregateResult[] mapped =
        [
            .. context.Results.Select(r =>
                SearchAggregateResult.Create(
                    new ProviderIdentifier(r.Id ?? string.Empty),
                    new Name(r.Name ?? string.Empty),
                    new SearchAddress(FullAddress: r.Address ?? string.Empty),
                    new SearchType(r.TypeName ?? string.Empty),
                    (r.GroupName is null || r.GroupUid is null)
                        ? null
                        : new GroupDetail(name: r.GroupName, uid: r.GroupUid),
                    r.LocalAuthorityName is null
                        ? null
                        : new SearchLocalAuthority(r.LocalAuthorityName),
                    new SearchCategory(r.ProviderCategory ?? string.Empty),
                    MapProviderStatus(r.EstablishmentStatusCode, r.GroupStatusCode),
                    r.AcademyCount ?? 0))
        ];

        List<SearchFacet> facets =
        [
            .. context.Facets.Select(facetResult =>
                new SearchFacet(
                    facetResult.FacetName,
                    [
                        .. facetResult.Values.Select(facetValue =>
                            new FacetResult(
                                facetValue.Value,
                                facetValue.Label,
                                facetValue.Count))
                    ]))
        ];

        return new SearchResults<SearchAggregateResults, SearchFacets>
        {
            Results = new SearchAggregateResults(mapped),
            FacetResults = new SearchFacets(facets),
            TotalCount = context.TotalCount
        };
    }

    private static SearchProviderStatus? MapProviderStatus(
        int? establishmentStatusCode,
        int? groupStatusCode)
    {
        if (establishmentStatusCode is not null)
        {
            return establishmentStatusCode switch
            {
                1 => SearchProviderStatus.Open,
                2 => SearchProviderStatus.Closed,
                3 => SearchProviderStatus.ProposedToOpen,
                4 => SearchProviderStatus.OpenButProposedToClose,
                _ => null
            };
        }

        return groupStatusCode switch
        {
            1 => SearchProviderStatus.Open,
            2 => SearchProviderStatus.Closed,
            _ => null
        };
    }
}
