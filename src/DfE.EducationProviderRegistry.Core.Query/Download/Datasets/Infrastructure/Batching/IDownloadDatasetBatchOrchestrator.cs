namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;

public interface IDownloadDatasetBatchOrchestrator
{
    IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<
        DatasetProfileExportItem>> OrchestrateBatches(
        string[] fileNameKeys,
        DateTime downloadDate);
}
