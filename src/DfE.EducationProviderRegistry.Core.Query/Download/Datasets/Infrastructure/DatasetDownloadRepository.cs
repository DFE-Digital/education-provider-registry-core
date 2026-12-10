using System.IO.Compression;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Models;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.QueryEngine.DataTransferObjects;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.Options;
using EstablishmentDownloadDto = DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.DataTransferObjects.EstablishmentDownloadDto;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;

public sealed class DatasetDownloadRepository : IDatasetDownloadRepository
{
    private const string TempSubfolderName = "dfe-epr-datasets";
    private const string ZipDataType = "application/zip";
    private const string ZipFormat = "zip";
    private const string ZipExtension = ".zip";
    private const int StreamBufferSize = 32 * 1024;

    private readonly IZipExportService<EstablishmentDownloadAggregate> _establishmentZipExportService;
    private readonly IZipExportService<GroupDownloadAggregate> _groupZipExportService;
    private readonly IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> _profilesOptions;

    public DatasetDownloadRepository(
        IZipExportService<EstablishmentDownloadAggregate> establishmentZipExportService,
        IZipExportService<GroupDownloadAggregate> groupZipExportService,
        IOptionsSnapshot<Dictionary<string, ConfiguredSpecificationProfile>> profilesOptions)
    {
        ArgumentNullException.ThrowIfNull(establishmentZipExportService);
        ArgumentNullException.ThrowIfNull(groupZipExportService);
        ArgumentNullException.ThrowIfNull(profilesOptions);

        _establishmentZipExportService = establishmentZipExportService;
        _groupZipExportService = groupZipExportService;
        _profilesOptions = profilesOptions;
    }

    public async Task<DatasetFile?> DownloadDatasetByNameAsync(
        string datasetName,
        string[] fileNameKeys,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(datasetName);
        ArgumentNullException.ThrowIfNull(fileNameKeys);

        if (fileNameKeys.Length == 0)
        {
            return null;
        }

        Dictionary<string, ConfiguredSpecificationProfile> profiles =
            new(_profilesOptions.Value, StringComparer.OrdinalIgnoreCase);

        DateTime downloadDate = DateTime.Now;
        string archiveBaseName = $"{datasetName}_{downloadDate:yyyyMMdd}";

        List<(string ProfileKey, string CsvFileName, ISpecification<EstablishmentDownloadAggregate>? SpecificationOverride)> establishmentItems = [];
        List<(string ProfileKey, string CsvFileName, ISpecification<GroupDownloadAggregate>? SpecificationOverride)> groupItems = [];

        foreach (string fileKey in fileNameKeys)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!profiles.TryGetValue(fileKey, out ConfiguredSpecificationProfile? profile) || profile is null)
            {
                throw new InvalidOperationException(
                    $"Configured specification profile '{fileKey}' was not found in 'ExportProfiles'.");
            }

            string csvFileName = $"{fileKey}_{downloadDate:yyyyMMdd}.csv";

            if (IsGroupProfile(profile))
            {
                groupItems.Add((fileKey, csvFileName, null));
            }
            else
            {
                establishmentItems.Add((fileKey, csvFileName, null));
            }
        }

        DatasetFile? establishmentZip = establishmentItems.Count > 0
            ? await _establishmentZipExportService.ExportProfileBatchToZipAsync<EstablishmentDownloadDto>(
                TempSubfolderName,
                $"{archiveBaseName}_est",
                establishmentItems,
                cancellationToken)
            : null;

        DatasetFile? groupZip = groupItems.Count > 0
            ? await _groupZipExportService.ExportProfileBatchToZipAsync<GroupDownloadDto>(
                TempSubfolderName,
                $"{archiveBaseName}_grp",
                groupItems,
                cancellationToken)
            : null;

        if (establishmentZip is not null && groupZip is null)
        {
            return RenameArchive(establishmentZip, archiveBaseName);
        }

        if (groupZip is not null && establishmentZip is null)
        {
            return RenameArchive(groupZip, archiveBaseName);
        }

        if (establishmentZip is null || groupZip is null)
        {
            return null;
        }

        return await MergeZipFilesAsync(
            archiveBaseName,
            [establishmentZip, groupZip],
            cancellationToken);
    }

    private static bool IsGroupProfile(ConfiguredSpecificationProfile profile)
    {
        return profile.SelectedColumns.Any(col =>
            col.StartsWith("Group", StringComparison.OrdinalIgnoreCase));
    }

    private static Stream GetDatasetStream(DatasetFile file)
    {
        return file.FileStream;
    }

    private static DatasetFile RenameArchive(DatasetFile source, string archiveBaseName)
    {
        string fileName = $"{archiveBaseName}{ZipExtension}";
        Stream sourceStream = GetDatasetStream(source);

        return new DatasetFile(
            fileName,
            source.DataType,
            source.DataFormat,
            sourceStream.Length,
            sourceStream);
    }

    private static async Task<DatasetFile> MergeZipFilesAsync(
        string archiveBaseName,
        IReadOnlyList<DatasetFile> sourceArchives,
        CancellationToken cancellationToken)
    {
        string stagingDir = Path.Combine(
            Path.GetTempPath(),
            TempSubfolderName,
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(stagingDir);

        string mergedZipName = $"{archiveBaseName}{ZipExtension}";
        string mergedZipPath = Path.Combine(stagingDir, mergedZipName);

        try
        {
            await using (FileStream outputStream = new(
                mergedZipPath,
                FileMode.CreateNew,
                FileAccess.ReadWrite,
                FileShare.None,
                bufferSize: StreamBufferSize,
                options: FileOptions.Asynchronous))
            {
                using ZipArchive destinationArchive = new(outputStream, ZipArchiveMode.Create, leaveOpen: false);

                foreach (DatasetFile archiveFile in sourceArchives)
                {
                    Stream sourceStream = GetDatasetStream(archiveFile);
                    await using (sourceStream)
                    {
                        sourceStream.Position = 0;
                        using ZipArchive sourceArchive = new(sourceStream, ZipArchiveMode.Read, leaveOpen: true);

                        foreach (ZipArchiveEntry entry in sourceArchive.Entries)
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            ZipArchiveEntry destEntry = destinationArchive.CreateEntry(entry.FullName, CompressionLevel.Optimal);
                            await using Stream entryStream = entry.Open();
                            await using Stream destEntryStream = destEntry.Open();
                            await entryStream.CopyToAsync(destEntryStream, cancellationToken);
                        }
                    }
                }
            }

            FileStream mergedStream = new(
                mergedZipPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: StreamBufferSize,
                options: FileOptions.Asynchronous | FileOptions.DeleteOnClose);

            return new DatasetFile(
                mergedZipName,
                ZipDataType,
                ZipFormat,
                mergedStream.Length,
                mergedStream);
        }
        catch
        {
            foreach (DatasetFile archiveFile in sourceArchives)
            {
                await GetDatasetStream(archiveFile).DisposeAsync();
            }

            if (Directory.Exists(stagingDir))
            {
                try
                {
                    Directory.Delete(stagingDir, recursive: true);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // Best-effort cleanup on failure
                }
            }

            throw;
        }
    }
}
