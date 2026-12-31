using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.TestDoubles;

public static class DatasetBatchExporterTestDouble
{
    public sealed class Capture
    {
        public string? TempSubfolderName { get; internal set; }
        public string? ArchiveBaseName { get; internal set; }
        public IReadOnlyList<DatasetProfileExportItem>? Items { get; internal set; }
    }

    public static Mock<IDatasetBatchExporter> Mock() => new();

    public static Mock<IDatasetBatchExporter> For(DatasetFile? result)
    {
        Mock<IDatasetBatchExporter> mock = Mock();

        mock.Setup(exporter =>
            exporter.ExportAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<DatasetProfileExportItem>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        return mock;
    }

    public static Mock<IDatasetBatchExporter> ForCapturing(DatasetFile? result, Capture capture)
    {
        Mock<IDatasetBatchExporter> mock = Mock();

        mock.Setup(exporter =>
            exporter.ExportAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<DatasetProfileExportItem>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, IReadOnlyList<DatasetProfileExportItem>, CancellationToken>(
                (tempSubfolderName, archiveBaseName, items, _) =>
                {
                    capture.TempSubfolderName = tempSubfolderName;
                    capture.ArchiveBaseName = archiveBaseName;
                    capture.Items = items;
                })
            .ReturnsAsync(result);

        return mock;
    }
}
