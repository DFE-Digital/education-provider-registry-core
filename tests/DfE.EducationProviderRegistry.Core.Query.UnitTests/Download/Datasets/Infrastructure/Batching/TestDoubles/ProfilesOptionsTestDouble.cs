using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using Microsoft.Extensions.Options;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ProfilesOptionsTestDouble
{
    public static Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> Mock(
        Dictionary<string, ConfiguredSpecificationProfile>? profiles = null,
        MockBehavior behavior = MockBehavior.Strict)
    {
        Mock<IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>>> optionsMock = new(behavior);
        optionsMock
            .SetupGet(options => options.Value)
            .Returns(profiles ?? []);

        return optionsMock;
    }
}
