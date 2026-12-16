using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public abstract class ZipOperationBase(ILogger? logger)
{
    protected const int StreamBufferSize = 32 * 1024;
    private const string ZipExtension = ".zip";

    protected ILogger? Logger { get; } = logger;

    protected async Task<DatasetFile> ExecuteStagedZipAsync(
        string tempSubfolderName,
        string archiveBaseName,
        Func<string, string, Task> produceArchiveAsync,
        Func<Task>? onErrorAsync = null,
        bool verifyOutputExists = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tempSubfolderName);
        ArgumentException.ThrowIfNullOrWhiteSpace(archiveBaseName);
        ArgumentNullException.ThrowIfNull(produceArchiveAsync);

        string stagingDirectory = CreateStagingDirectory(tempSubfolderName);
        string zipFileName = BuildZipFileName(archiveBaseName);
        string zipOutputPath = Path.Combine(stagingDirectory, zipFileName);

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await produceArchiveAsync(stagingDirectory, zipOutputPath);

            if (verifyOutputExists && !File.Exists(zipOutputPath))
            {
                throw new FileNotFoundException(
                    $"Export zip file was not produced at '{zipOutputPath}'.",
                    zipOutputPath);
            }

            FileStream zipStream = OpenDeleteOnCloseReadStream(zipOutputPath);
            CleanupOnDisposeStream cleanupStream = new(
                zipStream,
                () => DeleteStagingDirectory(stagingDirectory, recursive: false));

            return CreateDatasetFile(zipFileName, cleanupStream);
        }
        catch
        {
            if (onErrorAsync is not null)
            {
                await onErrorAsync();
            }

            DeleteStagingDirectory(stagingDirectory, recursive: true);
            throw;
        }
    }

    protected static DatasetFile CreateDatasetFile(
        string zipFileName, Stream zipStream)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(zipFileName);
        ArgumentNullException.ThrowIfNull(zipStream);

        const string ZipDataType = "application/zip";
        const string ZipFormat = "zip";

        return new DatasetFile(
            zipFileName,
            ZipDataType,
            ZipFormat,
            zipStream.Length,
            zipStream);
    }

    private static string CreateStagingDirectory(string tempSubfolderName)
    {
        string stagingDirectory = Path.Combine(
            Path.GetTempPath(),
            tempSubfolderName,
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(stagingDirectory);
        return stagingDirectory;
    }

    private static string BuildZipFileName(string archiveBaseName)
    {
        string normalizedArchiveName =
            Path.GetFileNameWithoutExtension(archiveBaseName.Trim());

        return $"{normalizedArchiveName}{ZipExtension}";
    }

    private static FileStream OpenDeleteOnCloseReadStream(string filePath)
    {
        return new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: StreamBufferSize,
            options: FileOptions.Asynchronous | FileOptions.DeleteOnClose);
    }

    private void DeleteStagingDirectory(string stagingDirectory, bool recursive)
    {
        if (string.IsNullOrWhiteSpace(stagingDirectory) || !Directory.Exists(stagingDirectory))
        {
            return;
        }

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string fullStagingPath = Path.GetFullPath(stagingDirectory);
        string relativePath = Path.GetRelativePath(tempRoot, fullStagingPath);

        if (string.IsNullOrEmpty(relativePath) ||
            relativePath == "." ||
            Path.IsPathRooted(relativePath) ||
            relativePath.StartsWith("..", StringComparison.Ordinal))
        {
            Logger?.LogWarning(
                "Skipped deleting staging directory '{StagingDirectory}' because it is outside temp root '{TempRoot}'.",
                fullStagingPath,
                tempRoot);
            return;
        }

        try
        {
            Directory.Delete(fullStagingPath, recursive);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Logger?.LogWarning(
                ex,
                "Failed to clean up temporary staging directory '{StagingDirectory}'.",
                fullStagingPath);
        }
    }

    internal sealed class CleanupOnDisposeStream(
        Stream innerStream,
        Action? onDispose = null) : Stream
    {
        private readonly Stream _innerStream =
            innerStream ?? throw new ArgumentNullException(nameof(innerStream));
        private Action? _onDispose = onDispose;

        public override bool CanRead => _innerStream.CanRead;
        public override bool CanSeek => _innerStream.CanSeek;
        public override bool CanWrite => _innerStream.CanWrite;
        public override long Length => _innerStream.Length;
        public override long Position
        {
            get => _innerStream.Position;
            set => _innerStream.Position = value;
        }

        public override void Flush() => _innerStream.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) =>
            _innerStream.FlushAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) =>
            _innerStream.Read(buffer, offset, count);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            _innerStream.ReadAsync(buffer, cancellationToken);
        public override long Seek(long offset, SeekOrigin origin) =>
            _innerStream.Seek(offset, origin);
        public override void SetLength(long value) =>
            _innerStream.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) =>
            _innerStream.Write(buffer, offset, count);
        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) =>
            _innerStream.WriteAsync(buffer, cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _innerStream.Dispose();
                Interlocked.Exchange(ref _onDispose, null)?.Invoke();
            }

            base.Dispose(disposing);
        }

        public override async ValueTask DisposeAsync()
        {
            await _innerStream.DisposeAsync();
            Interlocked.Exchange(ref _onDispose, null)?.Invoke();
            GC.SuppressFinalize(this);
            await base.DisposeAsync();
        }
    }
}
