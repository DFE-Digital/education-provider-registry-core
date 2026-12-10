using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public interface IZipExportService<TEntity> where TEntity : class
{
    Task<DatasetFile?> ExportProfileBatchToZipAsync<TProjection>(
        string tempSubfolderName,
        string archiveBaseName,
        IReadOnlyList<
            (string ProfileKey, string CsvFileName, ISpecification<TEntity>? SpecificationOverride)> items,
        CancellationToken cancellationToken = default)
        where TProjection : class, new();
}
