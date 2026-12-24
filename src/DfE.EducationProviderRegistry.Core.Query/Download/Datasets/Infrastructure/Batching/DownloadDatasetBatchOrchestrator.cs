using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;

/// <summary>
/// Routes requested dataset profile keys to batch exporters using the first exporter
/// whose <see cref="IDatasetBatchExporter.CanHandle"/> predicate matches in DI registration order.
/// </summary>
public sealed class DownloadDatasetBatchOrchestrator : IDownloadDatasetBatchOrchestrator
{
    private readonly IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> _profilesOptions;
    private readonly IReadOnlyList<IDatasetBatchExporter> _exporters;

    public DownloadDatasetBatchOrchestrator(
        IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> profilesOptions,
        IEnumerable<IDatasetBatchExporter> exporters)
    {
        ArgumentNullException.ThrowIfNull(profilesOptions);
        ArgumentNullException.ThrowIfNull(exporters);

        _profilesOptions = profilesOptions;
        _exporters = exporters.ToList();
    }

    public IReadOnlyDictionary<IDatasetBatchExporter, IReadOnlyList<
        DatasetProfileExportItem>> OrchestrateBatches(
        string[] fileNameKeys,
        DateTime downloadDate)
    {
        ArgumentNullException.ThrowIfNull(fileNameKeys);

        Dictionary<string, ConfiguredSpecificationProfile> profiles =
            new(_profilesOptions.Value, StringComparer.OrdinalIgnoreCase);

        Dictionary<IDatasetBatchExporter, List<DatasetProfileExportItem>> grouped = [];

        foreach (string fileNameKey in fileNameKeys)
        {
            if (!profiles.TryGetValue(fileNameKey, out
                ConfiguredSpecificationProfile? profile) || profile is null)
            {
                throw new InvalidOperationException(
                    $"Configured specification profile '{fileNameKey}' was not found in 'FileDownloadProfiles'.");
            }

            // Exporters are evaluated in DI registration order; the first match wins.
            IDatasetBatchExporter? exporter =
                _exporters.FirstOrDefault(e =>
                    e.CanHandle(profile)) ??
                    throw new InvalidOperationException(
                        $"No dataset batch exporter matched profile '{fileNameKey}'.");

            string csvFileName = $"{fileNameKey}_{downloadDate:yyyyMMdd}.csv";

            if (!grouped.TryGetValue(exporter,
                out List<DatasetProfileExportItem>? bucket))
            {
                bucket = [];
                grouped[exporter] = bucket;
            }

            bucket.Add(new DatasetProfileExportItem(fileNameKey, csvFileName));
        }

        return grouped.ToDictionary(
            kvp => kvp.Key,
            kvp => (IReadOnlyList<DatasetProfileExportItem>)kvp.Value);
    }
}
