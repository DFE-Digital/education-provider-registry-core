using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public interface IZipExporter<TEntity> where TEntity : class
{
    Task<DatasetFile?> ExportFileBatchToZipAsync<TProjection>(
        string tempSubfolderName,
        string fileArchiveBaseName,
        IReadOnlyList<FileBatchItem<TEntity>> items,
        CancellationToken cancellationToken = default)
        where TProjection : class, new();
}
