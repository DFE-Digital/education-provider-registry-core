namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;

public interface ITempFileCleanupHandler
{
    void TryDeleteFile(string? filePath);
    void TryDeleteTempDirectory(string? directoryPath);
}
