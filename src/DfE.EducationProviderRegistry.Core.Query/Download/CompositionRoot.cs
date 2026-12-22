using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.Options;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Cleanup;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DataTransferObjects;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DfE.EducationProviderRegistry.Core.Query.Download;

/// <summary>
/// Registers application-level and infrastructure-level dependencies
/// required for download-focused behaviour.
/// </summary>
public static class CompositionRoot
{
    private const string FileDownloadsSectionName = "FileDownloads";

    public static IServiceCollection AddDownloadDatasetDependencies(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        BindOptions<DatasetDownloadOptions>(
            services,
            configuration,
            $"{FileDownloadsSectionName}:Datasets");

        AddSharedDownloadDependencies(services);

        services.TryAddScoped<
            IUseCase<
                DownloadDatasetsRequest,
                UseCaseResponse<DownloadDatasetsResponse>>,
            DownloadDatasetsUseCase>();

        AddDatasetBatchExporters(services);

        services.TryAddScoped<IDownloadDatasetBatchOrchestrator, DownloadDatasetBatchOrchestrator>();
        services.TryAddScoped<IDatasetDownloadRepository, DatasetDownloadRepository>();

        return services;
    }

    public static IServiceCollection AddSearchDownloadDependencies(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        BindOptions<SearchDownloadOptions>(
            services,
            configuration,
            $"{FileDownloadsSectionName}:Search");

        AddSharedDownloadDependencies(services);

        services.TryAddScoped<
            IUseCase<
                SearchDownloadRequest,
                UseCaseResponse<SearchDownloadResponse>>,
            SearchDownloadResultUseCase>();

        services.TryAddScoped<ISearchDownloadRepository, SearchDownloadRepository>();

        return services;
    }

    private static void BindOptions<TOptions>(
        IServiceCollection services,
        IConfiguration? configuration,
        string sectionPath)
        where TOptions : class
    {
        if (configuration is null)
        {
            return;
        }

        services
            .AddOptions<TOptions>()
            .Bind(configuration.GetSection(sectionPath))
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }

    private static void AddSharedDownloadDependencies(IServiceCollection services)
    {
        services.TryAddSingleton<ITempFileCleanupHandler, TempFileCleanupHandler>();
        services.TryAddSingleton<IBatchZipArchiveBuilder, BatchZipArchiveBuilder>();
        services.TryAddScoped(typeof(IZipExporter<>), typeof(ZipExporter<>));
        services.TryAddScoped<IZipFileMerger, ZipFileMerger>();
    }

    private static void AddDatasetBatchExporters(IServiceCollection services)
    {
        if (services.Any(descriptor => descriptor.ServiceType == typeof(IDatasetBatchExporter)))
        {
            return;
        }

        services.AddScoped<IDatasetBatchExporter>(serviceProvider =>
            new DatasetBatchExporter<GroupDownloadAggregate, GroupDownloadDto>(
                serviceProvider.GetRequiredService<IZipExporter<GroupDownloadAggregate>>(),
                profile => profile.SelectedColumns.Any(col =>
                    col.StartsWith("Group", StringComparison.OrdinalIgnoreCase)), "grp"));

        services.AddScoped<IDatasetBatchExporter>(serviceProvider =>
            new DatasetBatchExporter<EstablishmentDownloadAggregate, EstablishmentDownloadDto>(
                serviceProvider.GetRequiredService<IZipExporter<EstablishmentDownloadAggregate>>(),
                profile => !profile.SelectedColumns.Any(col =>
                    col.StartsWith("Group", StringComparison.OrdinalIgnoreCase)), "est"));
    }
}
