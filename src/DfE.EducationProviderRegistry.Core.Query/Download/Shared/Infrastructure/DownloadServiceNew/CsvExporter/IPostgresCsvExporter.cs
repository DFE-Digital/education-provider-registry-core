namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadServiceNew.CsvExporter;

public interface IPostgresCsvExporter
{
    Task ExportAsync(
        string outputPath,
        string query,
        CancellationToken cancellationToken);
}
