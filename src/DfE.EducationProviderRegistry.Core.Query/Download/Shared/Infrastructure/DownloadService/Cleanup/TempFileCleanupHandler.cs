using Microsoft.Extensions.Logging;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;

public sealed class TempFileCleanupHandler : ITempFileCleanupHandler
{
    private readonly ILogger<TempFileCleanupHandler> _logger;

    public TempFileCleanupHandler(ILogger<TempFileCleanupHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public void TryDeleteFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        try
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            File.Delete(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(
                ex,
                "Failed to delete file '{FilePath}' during cleanup.",
                filePath);
        }
    }

    public void TryDeleteTempDirectory(string? directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            return;
        }

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string fullDirectoryPath;

        try
        {
            fullDirectoryPath = Path.GetFullPath(directoryPath);
        }
        catch (Exception ex) when
            (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            _logger.LogWarning(
                ex,
                "Skipped deleting invalid temporary directory path '{DirectoryPath}'.",
                directoryPath);
            return;
        }

        if (!Directory.Exists(fullDirectoryPath))
        {
            return;
        }

        string relativePath = Path.GetRelativePath(tempRoot, fullDirectoryPath);

        if (string.IsNullOrEmpty(relativePath) ||
            relativePath == "." ||
            Path.IsPathRooted(relativePath) ||
            relativePath.StartsWith("..", StringComparison.Ordinal))
        {
            _logger.LogWarning(
                "Skipped deleting directory '{DirectoryPath}' because it is outside temp root '{TempRoot}'.",
                fullDirectoryPath,
                tempRoot);

            return;
        }

        try
        {
            Directory.Delete(fullDirectoryPath, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(
                ex,
                "Failed to delete temporary directory '{DirectoryPath}' during cleanup.",
                fullDirectoryPath);
        }
    }
}
