using DfE.EducationProviderRegistry.Core.Query.Groups;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Groups;

internal static class GetGroupsServiceCollectionExtensions
{
    internal static IServiceCollection AddGetGroups(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services
            .AddSharedFeatureDependencies(configuration)
            .AddGroupsUseCaseDependencies()
            .AddGroupsInfrastructureDependencies();

        return services;
    }
}
