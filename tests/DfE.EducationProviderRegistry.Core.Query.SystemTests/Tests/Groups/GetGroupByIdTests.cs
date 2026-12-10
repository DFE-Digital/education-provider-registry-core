using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;
using DfE.EducationProviderRegistry.Core.Query.SystemTests;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Groups;

public sealed class GetGroupByIdTests : UseCaseIntegrationTestBase
{
    public GetGroupByIdTests(IServiceProvider testServicesProvider)
        : base(testServicesProvider)
    {
    }

    protected override void ConfigureApplicationServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddGetGroups(configuration);
    }

    [Fact]
    public async Task Returns_MappedGroup()
    {
        // Arrange
        GroupAggregate group = new GroupAggregateBuilder()
            .WithGroupUid(12345)
            .WithName("Test Trust")
            .WithGroupId("TR001")
            .WithCompaniesHouseNumber("COMP123")
            .WithUkprn("10000001")
            .WithTypeName("MAT")
            .WithTypeCode("02")
            .Build();

        GroupAggregateSeedData seedData = new()
        {
            Group = group
        };

        await DatabaseFixture.SeedAsync<
            IEnumerable<GroupAggregateSeedData>, GroupAggregates>(
                [seedData], TestContext.Current.CancellationToken);

        GetGroupByGroupUidRequest request = new(GroupUid: "12345");

        // Act
        UseCaseResponse<GroupReadModelResponse> result =
            await ExecuteUseCase<GetGroupByGroupUidRequest, GroupReadModelResponse>(
                request, TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Model.Group);

        GroupReadModel actual = result.Model.Group;

        Assert.Equal(12345, actual.GroupUID);
        Assert.Equal("Test Trust", actual.Name);
        Assert.Equal("TR001", actual.GroupId);
        Assert.Equal("COMP123", actual.CompaniesHouseId);
        Assert.Equal("10000001", actual.UKPRN);
        Assert.Equal("MAT", actual.TypeName);
        Assert.Equal("02", actual.TypeCode);
    }
}
