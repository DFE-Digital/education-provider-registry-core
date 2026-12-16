using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;

public interface IDatasetBatchExporter
{
    bool CanHandle(ConfiguredSpecificationProfile specificationProfile);

    Task<DatasetFile?> ExportAsync(
        string tempSubfolderName,
        string fileArchiveBaseName,
        IReadOnlyList<DatasetProfileExportItem> items,
        CancellationToken cancellationToken);
}
