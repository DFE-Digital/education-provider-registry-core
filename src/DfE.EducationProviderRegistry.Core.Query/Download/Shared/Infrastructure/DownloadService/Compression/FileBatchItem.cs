using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed record FileBatchItem<TEntity>(
    string FileNameKey,
    string CsvFileName,
    ISpecification<TEntity>? SpecificationOverride = null)
    where TEntity : class;
