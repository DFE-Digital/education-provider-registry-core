using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching.TestDoubles;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.Batching;

public sealed class DatasetBatchExporterTests
{
    public sealed class TestAggregate
    {
        public int Id { get; init; }
    }

    public sealed class TestDto
    {
        public int Id { get; init; }
    }

    private static ConfiguredSpecificationProfile CreateProfile(
        params string[] selectedColumns) =>
            new()
            {
                SelectedColumns = selectedColumns
            };

    [Fact]
    public void Constructor_NullZipExporter_ThrowsArgumentNullException()
    {
        // arrange/act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetBatchExporter<TestAggregate, TestDto>(
                    zipExporter: null!,
                    canHandle: _ => true,
                    fileArchiveSuffix: "grp"));

        // assert
        Assert.Equal("zipExporter", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullCanHandle_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        // act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetBatchExporter<TestAggregate, TestDto>(
                    zipExporter: zipExporter.Object,
                    canHandle: null!,
                    fileArchiveSuffix: "grp"));

        // assert
        Assert.Equal("canHandle", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidFileArchiveSuffix_ThrowsArgumentException(string? suffix)
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        // act/assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DatasetBatchExporter<TestAggregate, TestDto>(
                zipExporter: zipExporter.Object,
                canHandle: _ => true,
                fileArchiveSuffix: suffix!));
    }

    [Fact]
    public void CanHandle_NullProfile_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(
                zipExporter.Object,
                _ => true,
                "grp");

        // act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                sut.CanHandle(null!));

        // assert
        Assert.Equal("specificationProfile", exception.ParamName);
    }

    [Fact]
    public void CanHandle_DelegatesToPredicate()
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        ConfiguredSpecificationProfile profile = CreateProfile("GroupName", "URN");
        ConfiguredSpecificationProfile? seenProfile = null;

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(
                zipExporter.Object,
                candidate =>
                {
                    seenProfile = candidate;
                    return candidate.SelectedColumns.Any(col =>
                        col.StartsWith("Group", StringComparison.OrdinalIgnoreCase));
                },
                "grp");

        // act
        bool result = sut.CanHandle(profile);

        // assert
        Assert.True(result);
        Assert.Same(profile, seenProfile);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ExportAsync_InvalidTempSubfolderName_ThrowsArgumentException(string? tempSubfolder)
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(zipExporter.Object, _ => true, "grp");

        // act/assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            sut.ExportAsync(
                tempSubfolder!,
                "archive",
                [],
                TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task ExportAsync_InvalidFileArchiveBaseName_ThrowsArgumentException(string? baseName)
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(zipExporter.Object, _ => true, "grp");

        // act/assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            sut.ExportAsync(
                "subfolder",
                baseName!,
                [],
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ExportAsync_NullItems_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(zipExporter.Object, _ => true, "grp");

        // act
        ArgumentNullException exception =
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                sut.ExportAsync(
                    "subfolder",
                    "archive",
                    null!,
                    TestContext.Current.CancellationToken));

        // assert
        Assert.Equal("items", exception.ParamName);
    }

    [Fact]
    public async Task ExportAsync_EmptyItems_ReturnsNullWithoutCallingZipExporter()
    {
        // arrange
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.Mock();

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(zipExporter.Object, _ => true, "grp");

        // act
        DatasetFile? result = await sut.ExportAsync(
            "subfolder",
            "archive",
            [],
            TestContext.Current.CancellationToken);

        // assert
        Assert.Null(result);
        zipExporter.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ExportAsync_NonEmptyItems_MapsBatchItemsAndAppendsSuffix()
    {
        // arrange
        using MemoryStream stream = new([1, 2, 3]);
        DatasetFile expectedFile =
            new("archive_grp.zip", "application/zip", "zip", 3, stream);

        IReadOnlyList<DatasetProfileExportItem> items =
        [
            new("key-1", "establishments.csv"),
            new("key-2", "contacts.csv")
        ];

        ZipExporterTestDouble.CaptureState capture = new();
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.MockForExport<TestDto>(expectedFile, capture);

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(
                zipExporter.Object,
                _ => true,
                "grp");

        CancellationToken token = TestContext.Current.CancellationToken;

        // act
        DatasetFile? result =
            await sut.ExportAsync("temp-dir", "provider-data", items, token);

        // assert
        Assert.Same(expectedFile, result);
        Assert.Equal("temp-dir", capture.Subfolder);
        Assert.Equal("provider-data_grp", capture.ArchiveName);
        Assert.Equal(token, capture.CancellationToken);

        Assert.NotNull(capture.Batch);
        Assert.Collection(
            capture.Batch!,
            first =>
            {
                Assert.Equal("key-1", first.FileNameKey);
                Assert.Equal("establishments.csv", first.CsvFileName);
            },
            second =>
            {
                Assert.Equal("key-2", second.FileNameKey);
                Assert.Equal("contacts.csv", second.CsvFileName);
            });

        zipExporter.Verify();
    }

    [Fact]
    public async Task ExportAsync_WhenZipExporterThrowsOperationCanceledException_PropagatesException()
    {
        // arrange
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        IReadOnlyList<DatasetProfileExportItem> items =
        [
            new("key-1", "establishments.csv")
        ];

        OperationCanceledException expectedException = new(cts.Token);

        ZipExporterTestDouble.CaptureState capture = new();
        Mock<IZipExporter<TestAggregate>> zipExporter =
            ZipExporterTestDouble.MockForExportException<TestDto>(
                expectedException,
                capture);

        DatasetBatchExporter<TestAggregate, TestDto> sut =
            new(
                zipExporter.Object,
                _ => true,
                "grp");

        // act & assert
        OperationCanceledException thrown =
            await Assert.ThrowsAsync<OperationCanceledException>(() =>
                sut.ExportAsync("temp-dir", "provider-data", items, cts.Token));

        Assert.Same(expectedException, thrown);
        Assert.Equal("temp-dir", capture.Subfolder);
        Assert.Equal("provider-data_grp", capture.ArchiveName);
        Assert.Equal(cts.Token, capture.CancellationToken);
        Assert.NotNull(capture.Batch);
        FileBatchItem<TestAggregate> batchItem = Assert.Single(capture.Batch!);
        Assert.Equal("key-1", batchItem.FileNameKey);
        Assert.Equal("establishments.csv", batchItem.CsvFileName);

        zipExporter.Verify();
    }
}
