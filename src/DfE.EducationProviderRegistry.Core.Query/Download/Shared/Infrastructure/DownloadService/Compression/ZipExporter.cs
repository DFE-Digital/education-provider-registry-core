using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed class ZipExporter<TEntity> : ZipOperationBase, IZipExporter<TEntity>
    where TEntity : class
{
    private readonly IFileDownloadBackgroundService<TEntity> _fileDownloadBackgroundService;
    private readonly IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> _profilesOptions;
    private readonly ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile> _specificationOrchestrator;

    public ZipExporter(
        IFileDownloadBackgroundService<TEntity> fileDownloadBackgroundService,
        IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> profilesOptions,
        ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile> specificationOrchestrator,
        ILogger<ZipExporter<TEntity>> logger)
        : base(logger)
    {
        ArgumentNullException.ThrowIfNull(fileDownloadBackgroundService);
        ArgumentNullException.ThrowIfNull(profilesOptions);
        ArgumentNullException.ThrowIfNull(specificationOrchestrator);

        _fileDownloadBackgroundService = fileDownloadBackgroundService;
        _profilesOptions = profilesOptions;
        _specificationOrchestrator = specificationOrchestrator;
    }

    public async Task<DatasetFile?> ExportFileBatchToZipAsync<TProjection>(
        string tempSubfolderName,
        string fileArchiveBaseName,
        IReadOnlyList<FileBatchItem<TEntity>> items,
        CancellationToken cancellationToken = default)
        where TProjection : class, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tempSubfolderName);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileArchiveBaseName);
        ArgumentNullException.ThrowIfNull(items);

        if (items.Count == 0)
        {
            return null;
        }

        List<FileDownloadRequest<TEntity, TProjection>> requests =
            BuildDownloadRequests<TProjection>(items, cancellationToken);

        return await ExecuteStagedZipAsync(
            tempSubfolderName,
            fileArchiveBaseName,
            (_, zipOutputPath) =>
                _fileDownloadBackgroundService
                    .QueueBatchZipAndWaitAsync(
                        requests,
                        zipOutputPath,
                        cancellationToken),
            verifyOutputExists: true,
            cancellationToken: cancellationToken);
    }

    private List<FileDownloadRequest<TEntity, TProjection>> BuildDownloadRequests<TProjection>(
        IReadOnlyList<FileBatchItem<TEntity>> items,
        CancellationToken cancellationToken)
        where TProjection : class, new()
    {
        Dictionary<string, ConfiguredSpecificationProfile> profiles =
            new(_profilesOptions.Value, StringComparer.OrdinalIgnoreCase);

        List<FileDownloadRequest<TEntity, TProjection>> requests = new(items.Count);

        foreach (FileBatchItem<TEntity> item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(item);
            ArgumentException.ThrowIfNullOrWhiteSpace(item.CsvFileName);

            ConfiguredSpecificationProfile profile =
                ResolveSpecificationProfile(profiles, item.FileNameKey);

            ISpecification<TEntity> specification =
                item.SpecificationOverride ??
                _specificationOrchestrator.Orchestrate(profile);

            IReadOnlyCollection<string> columns = [.. profile.SelectedColumns];

            Expression<Func<TEntity, TProjection>> projection =
                ConfiguredProjectionExpressionBuilder
                    .BuildDynamicProjection<TEntity, TProjection>(columns);

            requests.Add(
                new FileDownloadRequest<TEntity, TProjection>(
                    specification,
                    projection,
                    item.CsvFileName));
        }

        return requests;
    }

    private static ConfiguredSpecificationProfile ResolveSpecificationProfile(
        Dictionary<string, ConfiguredSpecificationProfile> profiles,
        string profileKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileKey);

        if (!profiles.TryGetValue(profileKey,
            out ConfiguredSpecificationProfile? profile) || profile is null)
        {
            throw new InvalidOperationException(
                $"Configured specification profile '{profileKey}' was not found in 'FileDownloadProfiles'.");
        }

        if (profile.SelectedColumns.Count == 0)
        {
            throw new InvalidOperationException(
                $"Configured specification profile '{profileKey}' has no SelectedColumns configured.");
        }

        return profile;
    }
}
