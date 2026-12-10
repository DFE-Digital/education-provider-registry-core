using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Search;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEducationProviderRegistryDatabaseFixture(this IServiceCollection services)
    {
        services.AddSingleton<ISeedDataHandler<IEnumerable<SearchAggregate>, SearchableSearchAggregates>, SearchAggregateCollectionSeedHandler>();
        services.AddSingleton<ISeedDataHandler<IEnumerable<EstablishmentAggregateSeedData>, EstablishmentAggregates>, EstablishmentAggregateSeeder>();
        services.AddSingleton<ISeedDataHandler<IEnumerable<GroupAggregateSeedData>, GroupAggregates>, GroupAggregateSeeder>();
        services.AddScoped<EducationProviderRegistryDatabaseFixture>();

        return services;
    }
}
