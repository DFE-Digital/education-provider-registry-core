using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.UseCases.GetEstablishments;
using DfE.EducationProviderRegistry.Core.Query.Shared;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Establishments.Extensions;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Establishments.GetEstablishments;

public sealed class GetEstablishmentsUseCaseTests : UseCaseIntegrationTestBase
{
    public GetEstablishmentsUseCaseTests(IServiceProvider testServicesProvider)
        : base(testServicesProvider)
    {
    }

    protected override void ConfigureApplicationServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddGetEstablishments(configuration);
    }

    [Fact]
    public async Task Returns_Results()
    {
        // Arrange
        const int seedCount = 10;

        IReadOnlyList<EstablishmentAggregate> establishments =
        [
            .. EstablishmentAggregateTestDoubles.StubMany(count: seedCount)
        ];

        IEnumerable<EstablishmentAggregateSeedData> seedData =
        [
            .. establishments.Select(establishment =>
                new EstablishmentAggregateSeedData
                {
                    Establishment = establishment
                })
        ];

        await DatabaseFixture.SeedAsync<
            IEnumerable<EstablishmentAggregateSeedData>,
            EstablishmentAggregates>(
            seedData,
            TestContext.Current.CancellationToken);

        GetEstablishmentsRequest request =
            GetEstablishmentsRequest.Create();

        // Act
        UseCaseResponse<IReadOnlyCollection<EstablishmentDetailsModel>> results =
            await ExecuteUseCase<
                GetEstablishmentsRequest,
                IReadOnlyCollection<EstablishmentDetailsModel>>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(results);
        Assert.Equal(seedCount, results.Model.Count);
    }

    [Fact]
    public async Task Returns_GovernorsForTheirEstablishments()
    {
        // Arrange
        EstablishmentAggregate firstEstablishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn("123456")
                .WithName("First School")
                .Build();

        EstablishmentGovernorAggregate firstGovernor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(123456L)
                .WithGovernorId("governor-1")
                .WithFirstName("John")
                .WithLastName("Smith")
                .Build();

        EstablishmentGovernorAggregate secondGovernor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(123456L)
                .WithGovernorId("governor-2")
                .WithFirstName("Jane")
                .WithLastName("Jones")
                .Build();

        EstablishmentAggregate secondEstablishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn("654321")
                .WithName("Second School")
                .Build();

        EstablishmentGovernorAggregate thirdGovernor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(654321L)
                .WithGovernorId("governor-3")
                .WithFirstName("Alex")
                .WithLastName("Williams")
                .Build();

        EstablishmentAggregate thirdEstablishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn("111111")
                .WithName("Third School")
                .Build();

        IEnumerable<EstablishmentAggregateSeedData> seedData =
        [
            new EstablishmentAggregateSeedData
            {
                Establishment = firstEstablishment,
                Governors =
                [
                    firstGovernor,
                    secondGovernor
                ]
            },
            new EstablishmentAggregateSeedData
            {
                Establishment = secondEstablishment,
                Governors =
                [
                    thirdGovernor
                ]
            },
            new EstablishmentAggregateSeedData
            {
                Establishment = thirdEstablishment
            }
        ];

        await DatabaseFixture.SeedAsync<
            IEnumerable<EstablishmentAggregateSeedData>,
            EstablishmentAggregates>(
            seedData,
            TestContext.Current.CancellationToken);

        GetEstablishmentsRequest request =
            GetEstablishmentsRequest.Create();

        // Act
        UseCaseResponse<IReadOnlyCollection<EstablishmentDetailsModel>> result =
            await ExecuteUseCase<
                GetEstablishmentsRequest,
                IReadOnlyCollection<EstablishmentDetailsModel>>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(3, result.Model.Count);

        EstablishmentDetailsModel first =
            Assert.Single(
                result.Model,
                establishment =>
                    establishment.Identifiers.Urn == "123456");

        Assert.Equal(2, first.Governors.Count());

        Assert.Contains(
            first.Governors,
            governor =>
                governor.Identifier ==
                new GovernanceIdentifier("governor-1"));

        Assert.Contains(
            first.Governors,
            governor =>
                governor.Identifier ==
                new GovernanceIdentifier("governor-2"));

        EstablishmentDetailsModel second =
            Assert.Single(
                result.Model,
                establishment =>
                    establishment.Identifiers.Urn == "654321");

        GovernorModel secondSchoolGovernor =
            Assert.Single(second.Governors);

        Assert.Equal(
            new GovernanceIdentifier("governor-3"),
            secondSchoolGovernor.Identifier);

        EstablishmentDetailsModel third =
            Assert.Single(
                result.Model,
                establishment =>
                    establishment.Identifiers.Urn == "111111");

        Assert.Empty(third.Governors);
    }
}
