using System.Diagnostics.CodeAnalysis;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using Moq;
using static DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.DatasetBatchExporterTests;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ZipExporterTestDouble
{
    public sealed class CaptureState
    {
        public string? Subfolder { get; set; }

        public string? ArchiveName { get; set; }

        public IReadOnlyList<FileBatchItem<TestAggregate>>? Batch { get; set; }

        public CancellationToken CancellationToken { get; set; }
    }

    public static Mock<IZipExporter<TestAggregate>> Mock(MockBehavior behavior = MockBehavior.Loose) =>
        new(behavior);

    public static Mock<IZipExporter<TestAggregate>> MockForExport<TDto>(
        DatasetFile? returnValue,
        CaptureState? capture = null,
        MockBehavior behavior = MockBehavior.Strict)
        where TDto : class, new()
    {
        Mock<IZipExporter<TestAggregate>> zipExporterMock = new(behavior);

        zipExporterMock
            .Setup(exporter => exporter.ExportFileBatchToZipAsync<TDto>(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<FileBatchItem<TestAggregate>>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, IReadOnlyList<FileBatchItem<TestAggregate>>, CancellationToken>(
                (subfolder, archiveName, batch, token) =>
                {
                    if (capture is null)
                    {
                        return;
                    }

                    capture.Subfolder = subfolder;
                    capture.ArchiveName = archiveName;
                    capture.Batch = batch;
                    capture.CancellationToken = token;
                })
            .ReturnsAsync(returnValue)
            .Verifiable();

        return zipExporterMock;
    }

    public static Mock<IZipExporter<TestAggregate>> MockForExportException<TDto>(
    Exception exceptionToThrow,
    CaptureState? capture = null,
    MockBehavior behavior = MockBehavior.Strict)
    where TDto : class, new()
    {
        Mock<IZipExporter<TestAggregate>> zipExporterMock = new(behavior);

        zipExporterMock
            .Setup(exporter => exporter.ExportFileBatchToZipAsync<TDto>(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<FileBatchItem<TestAggregate>>>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, string, IReadOnlyList<FileBatchItem<TestAggregate>>, CancellationToken>(
                (subfolder, archiveName, batch, token) =>
                {
                    if (capture is null)
                    {
                        return;
                    }

                    capture.Subfolder = subfolder;
                    capture.ArchiveName = archiveName;
                    capture.Batch = batch;
                    capture.CancellationToken = token;
                })
            .ThrowsAsync(exceptionToThrow)
            .Verifiable();

        return zipExporterMock;
    }
}
