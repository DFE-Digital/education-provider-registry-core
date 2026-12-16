using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.Batching;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.Compression;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DataTransferObjects;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using EstablishmentDownloadDto =
    DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DataTransferObjects.EstablishmentDownloadDto;

namespace DfE.EducationProviderRegistry.Core.Query.Download;

/// <summary>
/// Registers application-level and infrastructure-level dependencies
/// required for download-focused behaviour.
/// </summary>
public static class CompositionRoot
{
    public static IServiceCollection AddDownloadDatasetDependencies(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<
            IUseCase<
                DownloadDatasetsRequest,
                UseCaseResponse<DownloadDatasetsResponse>>,
            DownloadDatasetsUseCase>();

        if (!services.Any(d => d.ServiceType == typeof(IDatasetBatchExporter)))
        {
            services.AddScoped<IDatasetBatchExporter>(sp =>
                new DatasetBatchExporter<GroupDownloadAggregate, GroupDownloadDto>(
                    sp.GetRequiredService<IZipExporter<GroupDownloadAggregate>>(),
                    profile => profile.SelectedColumns.Any(col =>
                        col.StartsWith("Group", StringComparison.OrdinalIgnoreCase)),
                    "grp"));

            services.AddScoped<IDatasetBatchExporter>(sp =>
                new DatasetBatchExporter<EstablishmentDownloadAggregate, EstablishmentDownloadDto>(
                    sp.GetRequiredService<IZipExporter<EstablishmentDownloadAggregate>>(),
                    profile => !profile.SelectedColumns.Any(col =>
                        col.StartsWith("Group", StringComparison.OrdinalIgnoreCase)),
                    "est"));
        }

        services.TryAddScoped<IDownloadDatasetBatchOrchestrator, DownloadDatasetBatchOrchestrator>();
        services.TryAddScoped<IZipFileMerger, ZipFileMerger>();

        services.TryAddScoped<
            IDatasetDownloadRepository,
            DatasetDownloadRepository>();

        return services;
    }

    public static IServiceCollection AddSearchDownloadDependencies(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<
            IUseCase<
                SearchDownloadRequest,
                UseCaseResponse<SearchDownloadResponse>>,
            SearchDownloadResultUseCase>();

        services.TryAddScoped<
            ISearchDownloadRepository,
            SearchDownloadRepository>();

        return services;
    }
}
