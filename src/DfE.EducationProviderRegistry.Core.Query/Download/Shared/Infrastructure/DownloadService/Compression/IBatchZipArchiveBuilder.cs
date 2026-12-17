namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public interface IBatchZipArchiveBuilder
{
    Task BuildZipAsync(
        string zipOutputPath,
        IReadOnlyCollection<(string EntryName, string SourceFilePath)> entries,
        int bufferSize,
        CancellationToken cancellationToken);
}
