using System.IO.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed class BatchZipArchiveBuilderTests : IDisposable
{
    private sealed class RecordingCleanupHandler : ITempFileCleanupHandler
    {
        public List<string?> DeletedFiles { get; } = [];
        public List<string?> DeletedDirectories { get; } = [];

        public void TryDeleteFile(string? filePath) => DeletedFiles.Add(filePath);

        public void TryDeleteTempDirectory(string? directoryPath) =>
            DeletedDirectories.Add(directoryPath);
    }

    private readonly string _workspaceRoot;

    public BatchZipArchiveBuilderTests()
    {
        _workspaceRoot =
            Path.Combine(
                Path.GetTempPath(),
                "BatchZipArchiveBuilderTests",
                Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_workspaceRoot);
    }

    public void Dispose()
    {
        if (Directory.Exists(_workspaceRoot))
        {
            try
            {
                Directory.Delete(_workspaceRoot, recursive: true);
            }
            catch (IOException)
            {
                // Best-effort test cleanup.
            }
            catch (UnauthorizedAccessException)
            {
                // Best-effort test cleanup.
            }
        }
    }

    [Fact]
    public void Constructor_NullCleanupHandler_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                new BatchZipArchiveBuilder(null!));

        // assert
        Assert.Equal("fileCleanupHandler", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BuildZipAsync_InvalidOutputPath_ThrowsArgumentExceptionAsync(string? zipOutputPath)
    {
        // arrange
        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);
        (string, string)[] entries = [];

        // act & assert
        await Assert.ThrowsAnyAsync<ArgumentException>(() =>
            sut.BuildZipAsync(zipOutputPath!, entries, bufferSize: 4096, CancellationToken.None));
        Assert.Empty(cleanupHandler.DeletedFiles);
    }

    [Fact]
    public async Task BuildZipAsync_NullEntries_ThrowsArgumentNullExceptionAsync()
    {
        // arrange
        string outputPath = Path.Combine(_workspaceRoot, "out.zip");
        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);

        // act & assert
        ArgumentNullException exception =
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                sut.BuildZipAsync(outputPath, null!, bufferSize: 4096, CancellationToken.None));

        Assert.Equal("entries", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task BuildZipAsync_NonPositiveBufferSize_ThrowsArgumentOutOfRangeExceptionAsync(int bufferSize)
    {
        // arrange
        string outputPath = Path.Combine(_workspaceRoot, "out.zip");
        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);
        (string, string)[] entries = [];

        // act & assert
        ArgumentOutOfRangeException exception =
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
                sut.BuildZipAsync(outputPath, entries, bufferSize, CancellationToken.None));

        Assert.Equal("bufferSize", exception.ParamName);
    }

    [Fact]
    public async Task BuildZipAsync_ValidEntries_CreatesArchiveWithExpectedContentsAndNormalizesSlashesAsync()
    {
        // arrange
        string sourceDir = Path.Combine(_workspaceRoot, "sources");
        Directory.CreateDirectory(sourceDir);

        string fileA = Path.Combine(sourceDir, "part-1.csv");
        string fileB = Path.Combine(sourceDir, "part-2.csv");
        await File.WriteAllTextAsync(fileA, "id,name\n1,Alpha\n", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(fileB, "id,name\n2,Beta\n", TestContext.Current.CancellationToken);

        string zipOutputPath =
            Path.Combine(_workspaceRoot, "nested", "exports", "dataset.zip");

        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);

        (string EntryName, string SourceFilePath)[] entries =
        [
            (@"datasets\part-1.csv", fileA),
            ("datasets/part-2.csv", fileB)
        ];

        // act
        await sut.BuildZipAsync(zipOutputPath, entries, bufferSize: 4096, CancellationToken.None);

        // assert
        Assert.True(File.Exists(zipOutputPath));
        Assert.Empty(cleanupHandler.DeletedFiles);
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(zipOutputPath)!));

        using ZipArchive archive = ZipFile.OpenRead(zipOutputPath);
        Assert.Equal(2, archive.Entries.Count);

        ZipArchiveEntry? entryA = archive.GetEntry("datasets/part-1.csv");
        ZipArchiveEntry? entryB = archive.GetEntry("datasets/part-2.csv");
        Assert.NotNull(entryA);
        Assert.NotNull(entryB);

        using StreamReader readerA = new(entryA.Open());
        using StreamReader readerB = new(entryB.Open());
        Assert.Equal("id,name\n1,Alpha\n", await readerA.ReadToEndAsync(TestContext.Current.CancellationToken));
        Assert.Equal("id,name\n2,Beta\n", await readerB.ReadToEndAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task BuildZipAsync_OverwritesExistingZipAtomicallyAsync()
    {
        // arrange
        string zipOutputPath = Path.Combine(_workspaceRoot, "dataset.zip");
        await File.WriteAllTextAsync(zipOutputPath, "stale content", TestContext.Current.CancellationToken);

        string sourceFile = Path.Combine(_workspaceRoot, "fresh.csv");
        await File.WriteAllTextAsync(sourceFile, "fresh-data", TestContext.Current.CancellationToken);

        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);

        // act
        await sut.BuildZipAsync(
            zipOutputPath,
            [("fresh.csv", sourceFile)],
            bufferSize: 4096,
            CancellationToken.None);

        // assert
        using ZipArchive archive = ZipFile.OpenRead(zipOutputPath);
        ZipArchiveEntry entry = Assert.Single(archive.Entries);
        Assert.Equal("fresh.csv", entry.FullName);
        Assert.Empty(cleanupHandler.DeletedFiles);
    }

    [Theory]
    [InlineData("../escape.csv")]
    [InlineData(@"..\escape.csv")]
    [InlineData("/etc/passwd")]
    [InlineData("datasets/../../secret.csv")]
    public async Task BuildZipAsync_TraversalEntryName_ThrowsAndCleansUpTempArchiveAsync(string entryName)
    {
        // arrange
        string sourceFile = Path.Combine(_workspaceRoot, "data.csv");
        await File.WriteAllTextAsync(sourceFile, "value", TestContext.Current.CancellationToken);

        string zipOutputPath = Path.Combine(_workspaceRoot, "dataset.zip");
        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);

        // act & assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            sut.BuildZipAsync(
                zipOutputPath,
                [(entryName, sourceFile)],
                bufferSize: 4096,
                CancellationToken.None));

        Assert.False(File.Exists(zipOutputPath));
        string? deletedTempPath = Assert.Single(cleanupHandler.DeletedFiles);
        Assert.NotNull(deletedTempPath);
        Assert.StartsWith(zipOutputPath, deletedTempPath, StringComparison.Ordinal);
        Assert.EndsWith(".tmp", deletedTempPath, StringComparison.Ordinal);
    }

    [Fact]
    public async Task BuildZipAsync_MissingSourceFile_ThrowsAndCleansUpTempArchiveAsync()
    {
        // arrange
        string missingSource = Path.Combine(_workspaceRoot, "does-not-exist.csv");
        string zipOutputPath = Path.Combine(_workspaceRoot, "dataset.zip");

        Mock<ITempFileCleanupHandler> cleanupMock = new(MockBehavior.Strict);
        string? capturedTempPath = null;
        cleanupMock
            .Setup(handler => handler.TryDeleteFile(It.IsAny<string?>()))
            .Callback<string?>(path => capturedTempPath = path);

        BatchZipArchiveBuilder sut = new(cleanupMock.Object);

        // act & assert
        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            sut.BuildZipAsync(
                zipOutputPath,
                [("data.csv", missingSource)],
                bufferSize: 4096,
                CancellationToken.None));

        Assert.False(File.Exists(zipOutputPath));
        Assert.NotNull(capturedTempPath);
        Assert.EndsWith(".tmp", capturedTempPath, StringComparison.Ordinal);
        cleanupMock.Verify(handler => handler.TryDeleteFile(capturedTempPath), Times.Once);
        cleanupMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task BuildZipAsync_WhenCancelledMidBuild_ThrowsOperationCanceledAndCleansUpTempArchiveAsync()
    {
        // arrange
        string sourceFile = Path.Combine(_workspaceRoot, "data.csv");
        await File.WriteAllTextAsync(sourceFile, "row1\nrow2\n", TestContext.Current.CancellationToken);

        string zipOutputPath = Path.Combine(_workspaceRoot, "dataset.zip");
        RecordingCleanupHandler cleanupHandler = new();
        BatchZipArchiveBuilder sut = new(cleanupHandler);

        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        // act & assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            sut.BuildZipAsync(
                zipOutputPath,
                [("data.csv", sourceFile)],
                bufferSize: 4096,
                cts.Token));

        Assert.False(File.Exists(zipOutputPath));
        string? deletedTempPath = Assert.Single(cleanupHandler.DeletedFiles);
        Assert.NotNull(deletedTempPath);
        Assert.EndsWith(".tmp", deletedTempPath, StringComparison.Ordinal);
    }
}
