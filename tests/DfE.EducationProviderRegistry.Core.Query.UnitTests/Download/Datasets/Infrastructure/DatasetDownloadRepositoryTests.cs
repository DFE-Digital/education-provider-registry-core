using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure.TestDoubles;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Datasets.Infrastructure;

public sealed class DatasetDownloadRepositoryTests
{
    private sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }

    private sealed class ThrowingDisposeStream(Exception disposeException) : MemoryStream
    {
        public override ValueTask DisposeAsync() =>
            ValueTask.FromException(disposeException);
    }

    private sealed class TrackingStream : MemoryStream
    {
        public bool IsDisposed { get; private set; }

        public override ValueTask DisposeAsync()
        {
            IsDisposed = true;
            return base.DisposeAsync();
        }
    }

    private sealed record LoggedEntry(
        LogLevel Level,
        EventId EventId,
        string Message,
        Exception? Exception);

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public List<LoggedEntry> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add(new LoggedEntry(logLevel, eventId, formatter(state, exception), exception));
    }

    private static readonly DateTimeOffset _fixedUtcNow =
        new(2026, 12, 23, 14, 30, 0, TimeSpan.Zero);

    private static IOptions<DatasetDownloadOptions> CreateOptions(string tempSubfolder = "dfe-epr-datasets") =>
        Microsoft.Extensions.Options.Options.Create(new DatasetDownloadOptions
        {
            TempSubfolderName = tempSubfolder
        });

    private static DatasetFile CreateDatasetFile(string fileName, Stream stream) =>
        new(fileName, "application/zip", "zip", stream.Length, stream);

    private static DatasetDownloadRepository CreateSut(
        Mock<IDownloadDatasetBatchOrchestrator>? orchestrator = null,
        Mock<IZipFileMerger>? archiveMerger = null,
        IOptions<DatasetDownloadOptions>? options = null,
        TimeProvider? timeProvider = null,
        RecordingLogger<DatasetDownloadRepository>? logger = null) =>
        new(
            (orchestrator ?? DownloadDatasetBatchOrchestratorTestDouble.Mock()).Object,
            (archiveMerger ?? ZipFileMergerTestDouble.Mock()).Object,
            options ?? CreateOptions(),
            timeProvider ?? new FixedTimeProvider(_fixedUtcNow),
            logger ?? new RecordingLogger<DatasetDownloadRepository>());

    [Fact]
    public void Constructor_NullBatchOrchestrator_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetDownloadRepository(
                    batchOrchestrator: null!,
                    ZipFileMergerTestDouble.Mock().Object,
                    CreateOptions(),
                    new FixedTimeProvider(_fixedUtcNow),
                    new RecordingLogger<DatasetDownloadRepository>()));

        // assert
        Assert.Equal("batchOrchestrator", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullArchiveMerger_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetDownloadRepository(
                    DownloadDatasetBatchOrchestratorTestDouble.Mock().Object,
                    archiveMerger: null!,
                    CreateOptions(),
                    new FixedTimeProvider(_fixedUtcNow),
                    new RecordingLogger<DatasetDownloadRepository>()));

        // assert
        Assert.Equal("archiveMerger", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullDownloadOptions_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new DatasetDownloadRepository(
                DownloadDatasetBatchOrchestratorTestDouble.Mock().Object,
                ZipFileMergerTestDouble.Mock().Object,
                downloadOptions: null!,
                new FixedTimeProvider(_fixedUtcNow),
                new RecordingLogger<DatasetDownloadRepository>()));

        // assert
        Assert.Equal("downloadOptions", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullTimeProvider_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetDownloadRepository(
                    DownloadDatasetBatchOrchestratorTestDouble.Mock().Object,
                    ZipFileMergerTestDouble.Mock().Object,
                    CreateOptions(),
                    timeProvider: null!,
                    new RecordingLogger<DatasetDownloadRepository>()));

        // assert
        Assert.Equal("timeProvider", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new DatasetDownloadRepository(
                    DownloadDatasetBatchOrchestratorTestDouble.Mock().Object,
                    ZipFileMergerTestDouble.Mock().Object,
                    CreateOptions(),
                    new FixedTimeProvider(_fixedUtcNow),
                    logger: null!));

        // assert
        Assert.Equal("logger", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidTempSubfolderName_ThrowsArgumentException(string? tempSubfolder)
    {
        // arrange & act & assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new DatasetDownloadRepository(
                DownloadDatasetBatchOrchestratorTestDouble.Mock().Object,
                ZipFileMergerTestDouble.Mock().Object,
                CreateOptions(tempSubfolder!),
                new FixedTimeProvider(_fixedUtcNow),
                new RecordingLogger<DatasetDownloadRepository>()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task DownloadDatasetByNameAsync_InvalidDatasetName_ThrowsArgumentException(string? datasetName)
    {
        // arrange
        DatasetDownloadRepository sut = CreateSut();

        // act & assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            sut.DownloadDatasetByNameAsync(
                datasetName!,
                ["key-1"],
                TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_NullFileNameKeys_ThrowsArgumentNullException()
    {
        // arrange
        DatasetDownloadRepository sut = CreateSut();

        // act
        ArgumentNullException exception =
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                sut.DownloadDatasetByNameAsync(
                    "providers",
                    null!,
                    TestContext.Current.CancellationToken));

        // assert
        Assert.Equal("fileNameKeys", exception.ParamName);
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_EmptyFileNameKeys_ReturnsNullWithoutCallingDependencies()
    {
        // arrange
        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.Mock();

        Mock<IZipFileMerger> archiveMerger = ZipFileMergerTestDouble.Mock();
        DatasetDownloadRepository sut = CreateSut(orchestrator, archiveMerger);

        // act
        DatasetFile? result =
            await sut.DownloadDatasetByNameAsync(
                "providers",
                [],
                TestContext.Current.CancellationToken);

        // assert
        Assert.Null(result);
        orchestrator.VerifyNoOtherCalls();
        archiveMerger.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_NoArchivesGenerated_ReturnsNullWithoutLogging()
    {
        // arrange
        string[] keys = ["key-1"];
        IReadOnlyList<DatasetProfileExportItem> items = [new("key-1", "key-1_20261223.csv")];

        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.For(result: null);
        Dictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches = new()
        {
            [exporter.Object] = items
        };

        DownloadDatasetBatchOrchestratorTestDouble.Capture orchestratorCapture = new();
        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.ForCapturing(batches, orchestratorCapture);

        Mock<IZipFileMerger> archiveMerger = ZipFileMergerTestDouble.Mock();
        RecordingLogger<DatasetDownloadRepository> logger = new();
        DatasetDownloadRepository sut = CreateSut(orchestrator, archiveMerger, logger: logger);

        // act
        DatasetFile? result = await sut.DownloadDatasetByNameAsync(
            "providers",
            keys,
            TestContext.Current.CancellationToken);

        // assert
        Assert.Null(result);
        Assert.Empty(logger.Entries);
        Assert.Equal(keys, orchestratorCapture.FileNameKeys);
        Assert.Equal(_fixedUtcNow.UtcDateTime, orchestratorCapture.DownloadDate);
        exporter.Verify(
            e => e.ExportAsync(
                "dfe-epr-datasets",
                "providers_20261223",
                items,
                TestContext.Current.CancellationToken),
            Times.Once);
        archiveMerger.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_SingleArchiveGenerated_RenamesAndReturnsWithoutDisposing()
    {
        // arrange
        string[] keys = ["key-1"];
        IReadOnlyList<DatasetProfileExportItem> items = [new("key-1", "key-1_20261223.csv")];

        await using TrackingStream stream = new();
        DatasetFile generated = CreateDatasetFile("providers_20261223_est.zip", stream);
        DatasetFile renamed = CreateDatasetFile("providers_20261223.zip", stream);

        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.For(generated);
        Dictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches = new()
        {
            [exporter.Object] = items
        };

        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.For(batches);

        ZipFileMergerTestDouble.Capture mergerCapture = new();
        Mock<IZipFileMerger> archiveMerger =
            ZipFileMergerTestDouble.ForRename(renamed, mergerCapture);

        DatasetDownloadRepository sut = CreateSut(orchestrator, archiveMerger);

        // act
        DatasetFile? result =
            await sut.DownloadDatasetByNameAsync(
                "providers",
                keys,
                TestContext.Current.CancellationToken);

        // assert
        Assert.Same(renamed, result);
        Assert.False(stream.IsDisposed);
        Assert.Same(generated, mergerCapture.RenameSourceArchive);
        Assert.Equal("providers_20261223", mergerCapture.RenameTargetBaseName);
        archiveMerger.Verify(
            m => m.MergeFilesAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IReadOnlyList<DatasetFile>>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_MultipleArchivesGenerated_MergesAndReturns()
    {
        // arrange
        string[] keys = ["grp-1", "est-1"];
        IReadOnlyList<DatasetProfileExportItem> groupItems = [new("grp-1", "grp-1_20261223.csv")];
        IReadOnlyList<DatasetProfileExportItem> estItems = [new("est-1", "est-1_20261223.csv")];

        await using TrackingStream groupStream = new();
        await using TrackingStream estStream = new();
        await using TrackingStream mergedStream = new();

        DatasetFile groupArchive = CreateDatasetFile("providers_20261223_grp.zip", groupStream);
        DatasetFile estArchive = CreateDatasetFile("providers_20261223_est.zip", estStream);
        DatasetFile mergedArchive = CreateDatasetFile("providers_20261223.zip", mergedStream);

        Mock<IDatasetBatchExporter> groupExporter = DatasetBatchExporterTestDouble.For(groupArchive);
        Mock<IDatasetBatchExporter> estExporter = DatasetBatchExporterTestDouble.For(estArchive);

        Dictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches = new()
        {
            [groupExporter.Object] = groupItems,
            [estExporter.Object] = estItems
        };

        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.For(batches);

        ZipFileMergerTestDouble.Capture mergerCapture = new();
        Mock<IZipFileMerger> archiveMerger =
            ZipFileMergerTestDouble.ForMerge(mergedArchive, mergerCapture);

        DatasetDownloadRepository sut =
            CreateSut(orchestrator, archiveMerger);

        // act
        DatasetFile? result =
            await sut.DownloadDatasetByNameAsync(
                "providers",
                keys,
                TestContext.Current.CancellationToken);

        // assert
        Assert.Same(mergedArchive, result);
        Assert.False(groupStream.IsDisposed);
        Assert.False(estStream.IsDisposed);
        Assert.False(mergedStream.IsDisposed);
        Assert.Equal("providers_20261223", mergerCapture.MergeTargetBaseName);
        Assert.Equal("dfe-epr-datasets", mergerCapture.MergeTempSubfolderName);
        Assert.NotNull(mergerCapture.MergeSourceArchives);
        Assert.Equal(2, mergerCapture.MergeSourceArchives.Count);
        Assert.Contains(groupArchive, mergerCapture.MergeSourceArchives);
        Assert.Contains(estArchive, mergerCapture.MergeSourceArchives);
        archiveMerger.Verify(
            m => m.RenameFileArchive(It.IsAny<DatasetFile>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_WhenMergeThrows_DisposesRemainingArchivesLogsErrorAndWarningAndRethrows()
    {
        // arrange
        string[] keys = ["grp-1", "est-1"];
        IReadOnlyList<DatasetProfileExportItem> groupItems = [new("grp-1", "grp-1_20261223.csv")];
        IReadOnlyList<DatasetProfileExportItem> estItems = [new("est-1", "est-1_20261223.csv")];

        ThrowingDisposeStream failingStream = new(new IOException("stream locked"));
        TrackingStream healthyStream = new();

        DatasetFile firstArchive = CreateDatasetFile("providers_20261223_grp.zip", failingStream);
        DatasetFile secondArchive = CreateDatasetFile("providers_20261223_est.zip", healthyStream);
        InvalidOperationException mergeException = new("merge failed");

        Mock<IDatasetBatchExporter> groupExporter = DatasetBatchExporterTestDouble.For(firstArchive);
        Mock<IDatasetBatchExporter> estExporter = DatasetBatchExporterTestDouble.For(secondArchive);

        Dictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches = new()
        {
            [groupExporter.Object] = groupItems,
            [estExporter.Object] = estItems
        };

        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.For(batches);

        Mock<IZipFileMerger> archiveMerger = ZipFileMergerTestDouble.ThrowingOnMerge(mergeException);
        RecordingLogger<DatasetDownloadRepository> logger = new();

        DatasetDownloadRepository sut = CreateSut(orchestrator, archiveMerger, logger: logger);

        // act
        InvalidOperationException thrown =
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.DownloadDatasetByNameAsync(
                    "providers",
                    keys,
                    TestContext.Current.CancellationToken));

        // assert
        Assert.Same(mergeException, thrown);
        Assert.True(healthyStream.IsDisposed);

        LoggedEntry errorEntry = Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Error);
        Assert.Same(mergeException, errorEntry.Exception);
        Assert.Contains("providers_20261223", errorEntry.Message, StringComparison.Ordinal);

        LoggedEntry warningEntry = Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);
        Assert.Contains("providers_20261223_grp.zip", warningEntry.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DownloadDatasetByNameAsync_WhenCancelledBeforeExport_ThrowsOperationCanceledException()
    {
        // arrange
        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        string[] keys = ["key-1"];
        IReadOnlyList<DatasetProfileExportItem> items = [new("key-1", "key-1_20261223.csv")];

        Mock<IDatasetBatchExporter> exporter = DatasetBatchExporterTestDouble.Mock();
        Dictionary<IDatasetBatchExporter, IReadOnlyList<DatasetProfileExportItem>> batches = new()
        {
            [exporter.Object] = items
        };

        Mock<IDownloadDatasetBatchOrchestrator> orchestrator =
            DownloadDatasetBatchOrchestratorTestDouble.For(batches);

        Mock<IZipFileMerger> archiveMerger = ZipFileMergerTestDouble.Mock();
        DatasetDownloadRepository sut = CreateSut(orchestrator, archiveMerger);

        // act & assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            sut.DownloadDatasetByNameAsync("providers", keys, cts.Token));

        exporter.VerifyNoOtherCalls();
        archiveMerger.VerifyNoOtherCalls();
    }
}
