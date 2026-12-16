using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public interface IZipFileMerger
{
    DatasetFile RenameFileArchive(
        DatasetFile source, string fileArchiveBaseName);

    Task<DatasetFile> MergeFilesAsync(
        string archiveBaseName,
        string tempSubfolderName,
        IReadOnlyList<DatasetFile> sourceFiles,
        CancellationToken cancellationToken);
}
