using DfE.Core.Libraries.CleanArchitecture.Application;
using DfE.EducationProviderRegistry.Core.Query.Download;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.Infrastructure;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Request;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Application.UseCases.Response;
using DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Download;

public sealed class DownloadCompositionRootTests
{
    private static ServiceCollection CreateTestServices()
    {
        ServiceCollection services = new();

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["eprweb_eprdat_dotnet_db_connection"] = "Host=localhost;Database=test;"
            })
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();

        services.AddDbContext<EducationProviderRegistryDbContext>(options =>
            options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid():N}"));

        return services;
    }

    private static ServiceProvider BuildValidatedProvider(ServiceCollection services) =>
        services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

    [Fact]
    public void AddDownloadDatasetDependencies_NullServices_ThrowsArgumentNullException()
    {
        // arrange
        IServiceCollection? services = null;

        // act
        ArgumentNullException exception =
            Assert.Throws<ArgumentNullException>(() =>
                CompositionRoot.AddDownloadDatasetDependencies(services!));

        // assert
        Assert.Equal("services", exception.ParamName);
    }

    [Fact]
    public async Task AddDownloadDatasetDependencies_RegistersDownloadDatasetsUseCase()
    {
        // arrange
        ServiceCollection services = CreateTestServices();
        services.AddDownloadDatasetDependencies();

        await using ServiceProvider serviceProvider = BuildValidatedProvider(services);
        using IServiceScope scope = serviceProvider.CreateScope();

        // act
        IUseCase<DownloadDatasetsRequest, UseCaseResponse<DownloadDatasetsResponse>>? useCase =
            scope.ServiceProvider.GetService<
                IUseCase<DownloadDatasetsRequest, UseCaseResponse<DownloadDatasetsResponse>>>();

        // assert
        Assert.NotNull(useCase);
    }

    [Fact]
    public async Task AddDownloadDatasetDependencies_RegistersDatasetDownloadRepository()
    {
        // arrange
        ServiceCollection services = CreateTestServices();
        CompositionRoot.AddDownloadDatasetDependencies(services);

        await using ServiceProvider provider = BuildValidatedProvider(services);
        using IServiceScope scope = provider.CreateScope();

        // act
        IDatasetDownloadRepository resolved =
            scope.ServiceProvider.GetRequiredService<IDatasetDownloadRepository>();

        // assert
        Assert.IsType<DatasetDownloadRepository>(resolved);
    }

    [Fact]
    public void AddDownloadDatasetDependencies_RegistersDependenciesWithScopedLifetime()
    {
        // arrange
        IServiceCollection services = new ServiceCollection();

        // act
        CompositionRoot.AddDownloadDatasetDependencies(services);

        // assert
        ServiceDescriptor useCaseDescriptor =
            Assert.Single(services, serviceDescriptor =>
                serviceDescriptor.ServiceType ==
                typeof(IUseCase<
                    DownloadDatasetsRequest,
                    UseCaseResponse<DownloadDatasetsResponse>>));

        Assert.Equal(ServiceLifetime.Scoped, useCaseDescriptor.Lifetime);

        ServiceDescriptor repositoryDescriptor =
            Assert.Single(services, serviceDescriptor =>
                serviceDescriptor.ServiceType == typeof(IDatasetDownloadRepository));

        Assert.Equal(ServiceLifetime.Scoped, repositoryDescriptor.Lifetime);
    }

    [Fact]
    public void AddDownloadDatasetDependencies_DoesNotRegisterDuplicates()
    {
        // arrange
        IServiceCollection services = new ServiceCollection();

        // act
        CompositionRoot.AddDownloadDatasetDependencies(services);
        CompositionRoot.AddDownloadDatasetDependencies(services);

        // assert
        int useCaseCount = services.Count(descriptor =>
            descriptor.ServiceType ==
            typeof(IUseCase<DownloadDatasetsRequest, UseCaseResponse<DownloadDatasetsResponse>>));

        int repositoryCount = services.Count(descriptor =>
            descriptor.ServiceType == typeof(IDatasetDownloadRepository));

        Assert.Equal(1, useCaseCount);
        Assert.Equal(1, repositoryCount);
    }
}
