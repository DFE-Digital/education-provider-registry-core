namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;

public sealed record DatasetProfileExportItem(
    string FileNameKey,
    string CsvFileName);
