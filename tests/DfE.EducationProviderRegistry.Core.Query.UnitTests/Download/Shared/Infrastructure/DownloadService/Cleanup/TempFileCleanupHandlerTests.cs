using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;
using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download.Shared.Infrastructure.DownloadService.Cleanup;

public sealed class TempFileCleanupHandlerTests : IDisposable
{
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

    private readonly string _outsideTempRoot;

    public TempFileCleanupHandlerTests()
    {
        _outsideTempRoot =
            Path.Combine(
                AppContext.BaseDirectory,
                "TempFileCleanupHandlerTests",
                Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_outsideTempRoot);
    }

    public void Dispose()
    {
        if (Directory.Exists(_outsideTempRoot))
        {
            try
            {
                Directory.Delete(_outsideTempRoot, recursive: true);
            }
            catch (IOException)
            {
                // Best-effort test scratch cleanup.
            }
            catch (UnauthorizedAccessException)
            {
                // Best-effort test scratch cleanup.
            }
        }
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        // arrange & act
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() =>
            new TempFileCleanupHandler(null!));

        // assert
        Assert.Equal("logger", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryDeleteFile_NullOrWhitespacePath_DoesNothingAndDoesNotLog(string? filePath)
    {
        // arrange
        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteFile(filePath);

        // assert
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteFile_MissingFile_DoesNothingAndDoesNotLog()
    {
        // arrange
        string missingFilePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.zip");
        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteFile(missingFilePath);

        // assert
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteFile_ExistingFile_DeletesFileAndDoesNotLog()
    {
        // arrange
        string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.txt");
        File.WriteAllText(filePath, "temporary payload");

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteFile(filePath);

        // assert
        Assert.False(File.Exists(filePath));
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteFile_WhenFileIsReadOnly_LogsWarningAndDoesNotThrow()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        // arrange
        string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.txt");
        File.WriteAllText(filePath, "read-only payload");
        File.SetAttributes(filePath, FileAttributes.ReadOnly);

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        try
        {
            // act
            sut.TryDeleteFile(filePath);
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
            }
        }

        // assert
        LoggedEntry warning = Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);
        Assert.IsType<UnauthorizedAccessException>(warning.Exception, exactMatch: false);
        Assert.Contains(filePath, warning.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void TryDeleteTempDirectory_NullOrWhitespacePath_DoesNothingAndDoesNotLog(string? directoryPath)
    {
        // arrange
        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(directoryPath);

        // assert
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteTempDirectory_MissingDirectory_DoesNothingAndDoesNotLog()
    {
        // arrange
        string missingDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(missingDirectory);

        // assert
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteTempDirectory_TempRootItself_SkipsDeletionAndLogsWarning()
    {
        // arrange
        string tempRoot = Path.GetTempPath();
        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(tempRoot);

        // assert
        Assert.True(Directory.Exists(tempRoot));
        LoggedEntry warning =
            Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);

        Assert.Contains("outside temp root", warning.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TryDeleteTempDirectory_DirectoryOutsideTempRoot_SkipsDeletionAndLogsWarning()
    {
        // arrange
        string outsideDirectory = Path.Combine(_outsideTempRoot, "keep-me");
        Directory.CreateDirectory(outsideDirectory);
        string sentinelFile = Path.Combine(outsideDirectory, "important.txt");
        File.WriteAllText(sentinelFile, "do not delete");

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(outsideDirectory);

        // assert
        Assert.True(Directory.Exists(outsideDirectory));
        Assert.True(File.Exists(sentinelFile));
        LoggedEntry warning =
            Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);

        Assert.Contains("outside temp root", warning.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TryDeleteTempDirectory_TraversalEscapingTempRoot_SkipsDeletionAndLogsWarning()
    {
        // arrange
        string nestedTempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(nestedTempDir);

        string outsideDirectory = Path.Combine(_outsideTempRoot, "traversal-target");
        Directory.CreateDirectory(outsideDirectory);
        string sentinelFile = Path.Combine(outsideDirectory, "data.csv");
        File.WriteAllText(sentinelFile, "protected");

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string escapeFromTempRoot = Path.GetRelativePath(tempRoot, outsideDirectory);
        string candidatePath = Path.Combine(tempRoot, escapeFromTempRoot);

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        try
        {
            // act
            sut.TryDeleteTempDirectory(candidatePath);
        }
        finally
        {
            if (Directory.Exists(nestedTempDir))
            {
                Directory.Delete(nestedTempDir, recursive: true);
            }
        }

        // assert
        Assert.True(Directory.Exists(outsideDirectory));
        Assert.True(File.Exists(sentinelFile));
        LoggedEntry warning =
            Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);

        Assert.Contains("outside temp root", warning.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void TryDeleteTempDirectory_ValidSubdirectoryInsideTempRoot_DeletesRecursivelyAndDoesNotLog()
    {
        // arrange
        string tempSubdir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string nestedDir = Path.Combine(tempSubdir, "nested");
        Directory.CreateDirectory(nestedDir);
        File.WriteAllText(Path.Combine(nestedDir, "part.csv"), "a,b");

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(tempSubdir);

        // assert
        Assert.False(Directory.Exists(tempSubdir));
        Assert.Empty(logger.Entries);
    }

    [Fact]
    public void TryDeleteTempDirectory_WhenFileInsideIsLocked_LogsWarningAndDoesNotThrow()
    {
        if (!OperatingSystem.IsWindows()) //
        {
            return;
        }

        // arrange
        string tempSubdir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempSubdir);
        string lockedFile = Path.Combine(tempSubdir, "locked.zip");
        File.WriteAllText(lockedFile, "busy");

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        using FileStream lockStream = new(
            lockedFile,
            FileMode.Open,
            FileAccess.ReadWrite,
            FileShare.None);

        try
        {
            // act
            sut.TryDeleteTempDirectory(tempSubdir);
        }
        finally
        {
            lockStream.Dispose();
            if (Directory.Exists(tempSubdir))
            {
                Directory.Delete(tempSubdir, recursive: true);
            }
        }

        // assert
        LoggedEntry warning =
            Assert.Single(logger.Entries, entry => entry.Level == LogLevel.Warning);

        Assert.IsType<IOException>(warning.Exception, exactMatch: false);
        Assert.Contains("Failed to delete temporary directory", warning.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TryDeleteTempDirectory_LongNonExistentPath_DoesNothingAndDoesNotLog()
    {
        // arrange
        int length = OperatingSystem.IsWindows() ? 4096 : 8192;
        string longPath = Path.Combine(Path.GetTempPath(), new string('a', length));

        RecordingLogger<TempFileCleanupHandler> logger = new();
        TempFileCleanupHandler sut = new(logger);

        // act
        sut.TryDeleteTempDirectory(longPath);

        // assert
        Assert.Empty(logger.Entries);
    }
}
