using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class DatasetBatchExporterTestDouble
{
    public static Mock<IDatasetBatchExporter> Mock(
        MockBehavior behavior = MockBehavior.Strict) =>
        new(behavior);

    public static Mock<IDatasetBatchExporter> MockMatching(
        ConfiguredSpecificationProfile profile,
        bool canHandle,
        MockBehavior behavior = MockBehavior.Strict)
    {
        Mock<IDatasetBatchExporter> exporterMock = new(behavior);
        exporterMock
            .Setup(exporter => exporter.CanHandle(profile))
            .Returns(canHandle);

        return exporterMock;
    }

    public static Mock<IDatasetBatchExporter> MockRouting(
        IReadOnlyDictionary<ConfiguredSpecificationProfile, bool> predicates,
        MockBehavior behavior = MockBehavior.Strict)
    {
        Mock<IDatasetBatchExporter> exporterMock = new(behavior);

        foreach ((ConfiguredSpecificationProfile profile, bool canHandle) in predicates)
        {
            exporterMock
                .Setup(exporter => exporter.CanHandle(profile))
                .Returns(canHandle);
        }

        return exporterMock;
    }
}
