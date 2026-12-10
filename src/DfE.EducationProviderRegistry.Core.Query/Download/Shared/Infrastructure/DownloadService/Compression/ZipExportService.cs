using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;

public sealed class ZipExportService<TEntity> : IZipExportService<TEntity> where TEntity : class
{
    private const string DefaultDataFormat = "zip";
    private const string ZipExtension = ".zip";
    private const int StreamBufferSize = 32 * 1024;

    private readonly IFileDownloadBackgroundService<TEntity> _fileDownloadBackgroundService;
    private readonly IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> _profilesOptions;
    private readonly ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile> _specificationOrchestrator;
    private readonly ILogger<ZipExportService<TEntity>> _logger;

    public ZipExportService(
        IFileDownloadBackgroundService<TEntity> fileDownloadBackgroundService,
        IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> profilesOptions,
        ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile> specificationOrchestrator,
        ILogger<ZipExportService<TEntity>> logger)
    {
        ArgumentNullException.ThrowIfNull(fileDownloadBackgroundService);
        ArgumentNullException.ThrowIfNull(profilesOptions);
        ArgumentNullException.ThrowIfNull(specificationOrchestrator);
        ArgumentNullException.ThrowIfNull(logger);

        _fileDownloadBackgroundService = fileDownloadBackgroundService;
        _profilesOptions = profilesOptions;
        _specificationOrchestrator = specificationOrchestrator;
        _logger = logger;
    }

    public async Task<DatasetFile?> ExportProfileBatchToZipAsync<TProjection>(
        string tempSubfolderName,
        string archiveBaseName,
        IReadOnlyList<(string ProfileKey, string CsvFileName, ISpecification<TEntity>? SpecificationOverride)> items,
        CancellationToken cancellationToken = default)
        where TProjection : class, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tempSubfolderName);
        ArgumentException.ThrowIfNullOrWhiteSpace(archiveBaseName);
        ArgumentNullException.ThrowIfNull(items);

        if (items.Count == 0)
        {
            return null;
        }

        List<FileDownloadRequest<TEntity, TProjection>> requests =
            BuildDownloadRequests<TProjection>(items, cancellationToken);

        string stagingDirectory = CreateStagingDirectory(tempSubfolderName);
        string zipFileName = BuildZipFileName(archiveBaseName);
        string zipOutputPath = Path.Combine(stagingDirectory, zipFileName);

        try
        {
            await _fileDownloadBackgroundService.QueueBatchZipAndWaitAsync(
                requests,
                zipOutputPath,
                cancellationToken);

            if (!File.Exists(zipOutputPath))
            {
                throw new FileNotFoundException(
                    $"Export zip file was not produced at '{zipOutputPath}'.",
                    zipOutputPath);
            }

            FileStream zipStream = OpenDeleteOnCloseStream(zipOutputPath);

            return new DatasetFile(
                DefaultDataFormat,
                zipFileName,
                zipFileName,
                zipStream.Length,
                zipStream);
        }
        catch
        {
            DeleteStagingDirectory(stagingDirectory);
            throw;
        }
    }

    private List<FileDownloadRequest<TEntity, TProjection>> BuildDownloadRequests<TProjection>(
        IReadOnlyList<(string ProfileKey, string CsvFileName, ISpecification<TEntity>? SpecificationOverride)> items,
        CancellationToken cancellationToken)
        where TProjection : class, new()
    {
        Dictionary<string, ConfiguredSpecificationProfile> profiles =
            new(_profilesOptions.Value, StringComparer.OrdinalIgnoreCase);

        List<FileDownloadRequest<TEntity, TProjection>> requests = new(items.Count);

        foreach ((string profileKey, string csvFileName, ISpecification<TEntity>? specificationOverride) in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentException.ThrowIfNullOrWhiteSpace(csvFileName);

            ConfiguredSpecificationProfile profile = ResolveProfile(profiles, profileKey);

            ISpecification<TEntity> specification =
                specificationOverride ??
                _specificationOrchestrator.Orchestrate(profile);

            IReadOnlyCollection<string> columns = [.. profile.SelectedColumns];

            Expression<Func<TEntity, TProjection>> projection =
                ConfiguredProjectionExpressionBuilder
                    .BuildDynamicProjection<TEntity, TProjection>(columns);

            requests.Add(
                new FileDownloadRequest<TEntity, TProjection>(
                    specification,
                    projection,
                    csvFileName));
        }

        return requests;
    }

    private static ConfiguredSpecificationProfile ResolveProfile(
        Dictionary<string, ConfiguredSpecificationProfile> profiles,
        string profileKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileKey);

        if (!profiles.TryGetValue(profileKey, out ConfiguredSpecificationProfile? profile) || profile is null)
        {
            throw new InvalidOperationException(
                $"Configured specification profile '{profileKey}' was not found in 'ExportProfiles'.");
        }

        if (profile.SelectedColumns.Count == 0)
        {
            throw new InvalidOperationException(
                $"Configured specification profile '{profileKey}' has no SelectedColumns configured.");
        }

        return profile;
    }

    private static string CreateStagingDirectory(string tempSubfolderName)
    {
        string stagingDirectory = Path.Combine(
            Path.GetTempPath(),
            tempSubfolderName,
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(stagingDirectory);
        return stagingDirectory;
    }

    private static string BuildZipFileName(string archiveBaseName)
    {
        string normalizedArchiveName = Path.GetFileNameWithoutExtension(archiveBaseName.Trim());
        return $"{normalizedArchiveName}{ZipExtension}";
    }

    private static FileStream OpenDeleteOnCloseStream(string filePath)
    {
        return new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: StreamBufferSize,
            options: FileOptions.Asynchronous | FileOptions.DeleteOnClose);
    }

    private void DeleteStagingDirectory(string stagingDirectory)
    {
        if (string.IsNullOrWhiteSpace(stagingDirectory) || !Directory.Exists(stagingDirectory))
        {
            return;
        }

        string tempRoot = Path.GetFullPath(Path.GetTempPath());
        string fullStagingPath = Path.GetFullPath(stagingDirectory);

        if (!fullStagingPath.StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(fullStagingPath, tempRoot, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Skipped deleting staging directory '{StagingDirectory}' because it is outside temp root '{TempRoot}'.",
                fullStagingPath,
                tempRoot);
            return;
        }

        try
        {
            Directory.Delete(fullStagingPath, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(
                ex,
                "Failed to clean up temporary export directory '{StagingDirectory}'.",
                fullStagingPath);
        }
    }
}
