using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.TestDoubles;

public static class DownloadDatasetBatchOrchestratorTestDouble
{
    public sealed class Capture
    {
        public string[]? FileNameKeys { get; internal set; }
        public DateTime DownloadDate { get; internal set; }
    }

    public static Mock<IDownloadDatasetBatchOrchestrator> Mock() => new();

    public static Mock<IDownloadDatasetBatchOrchestrator> For(
        IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches)
    {
        Mock<IDownloadDatasetBatchOrchestrator> mock = Mock();

        mock.Setup(orchestrator =>
            orchestrator.OrchestrateBatches(
                It.IsAny<string[]>(),
                It.IsAny<DateTime>()))
            .Returns(batches);

        return mock;
    }

    public static Mock<IDownloadDatasetBatchOrchestrator> ForCapturing(
        IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches,
        Capture capture)
    {
        Mock<IDownloadDatasetBatchOrchestrator> mock = Mock();

        mock.Setup(orchestrator =>
            orchestrator.OrchestrateBatches(
                It.IsAny<string[]>(),
                It.IsAny<DateTime>()))
            .Callback<string[], DateTime>((fileNameKeys, downloadDate) =>
            {
                capture.FileNameKeys = fileNameKeys;
                capture.DownloadDate = downloadDate;
            })
            .Returns(batches);

        return mock;
    }
}

