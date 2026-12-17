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
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return;
        }

        try
        {
            File.Delete(filePath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger
                .LogWarning(
                    ex,
                    "Failed to delete file '{FilePath}' during cleanup.",
                    filePath);
        }
    }

    public void TryDeleteTempDirectory(string? directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
        {
            return;
        }

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string fullDirectoryPath = Path.GetFullPath(directoryPath);
        string relativePath = Path.GetRelativePath(tempRoot, fullDirectoryPath);

        if (string.IsNullOrEmpty(relativePath) ||
            relativePath == "." ||
            Path.IsPathRooted(relativePath) ||
            relativePath.StartsWith("..", StringComparison.Ordinal))
        {
            _logger
                .LogWarning(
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
            _logger
                .LogWarning(
                    ex,
                    "Failed to delete temporary directory '{DirectoryPath}' during cleanup.",
                    fullDirectoryPath);
        }
    }
}
