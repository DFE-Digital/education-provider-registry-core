using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Groups.GetGroupByUId;

public sealed class GetGroupByUidIdTests : UseCaseIntegrationTestBase
{
    public GetGroupByUidIdTests(IServiceProvider testServicesProvider)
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
    public async Task Returns_Failure_WhenGroupDoesNotExist()
    {
        // Arrange
        GetGroupByGroupUidRequest request = new(GroupUid: "99999999");

        // Act
        UseCaseResponse<GroupReadModelResponse> result =
            await ExecuteUseCase<GetGroupByGroupUidRequest, GroupReadModelResponse>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.Null(result.Model.Group);
        Assert.False(result.SuccessfulRequest);
        Assert.Equal("Group with GroupUid 99999999 not found.", result.ErrorMessage);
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

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>([seedData], TestContext.Current.CancellationToken);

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

        Assert.Empty(actual.Establishments);
        Assert.Empty(actual.Governors);
    }

    [Fact]
    public async Task Returns_GroupWithEstablishments()
    {
        // Arrange
        const long groupUid = 12345;

        GroupAggregate group = new GroupAggregateBuilder()
            .WithGroupUid(groupUid)
            .Build();

        GroupEstablishmentAggregate establishment1 = new()
        {
            GroupUid = group.GroupUid,
            EstablishmentUrn = "123456",
            EstablishmentName = "Test Establishment 1"
        };

        GroupEstablishmentAggregate establishment2 = new()
        {
            GroupUid = group.GroupUid,
            EstablishmentUrn = "999999",
            EstablishmentName = "Test Establishment 2"
        };

        GroupEstablishmentAggregate nonMatchingEstablishment = new()
        {
            GroupUid = group.GroupUid + 1, // does not match
            EstablishmentUrn = "999999",
            EstablishmentName = "Test Establishment 2"
        };

        GroupAggregateSeedData seed = new()
        {
            Group = group,
            Establishments = [establishment1, establishment2, nonMatchingEstablishment],
        };

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>([seed], TestContext.Current.CancellationToken);


        GetGroupByGroupUidRequest request = new(GroupUid: groupUid.ToString());

        // Act
        UseCaseResponse<GroupReadModelResponse> result =
            await ExecuteUseCase<GetGroupByGroupUidRequest, GroupReadModelResponse>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Model.Group);
        Assert.Empty(result.Model.Group.Governors);

        Assert.Collection(
            result.Model.Group.Establishments,
            establishment =>
            {
                Assert.Equal("123456", establishment.Urn);
                Assert.Equal("Test Establishment 1", establishment.Name);
            },
            establishment =>
            {
                Assert.Equal("999999", establishment.Urn);
                Assert.Equal("Test Establishment 2", establishment.Name);
            });
    }

    [Fact]
    public async Task Returns_GroupWithGovernors()
    {
        // Arrange
        const long groupUid = 12345;

        GroupAggregate group = new GroupAggregateBuilder()
            .WithGroupUid(groupUid)
            .Build();

        GroupAggregateSeedData seed = new()
        {
            Group = group,
            Governors =
            [
                new GroupGovernorAggregateBuilder()
                    .WithGroupUid(groupUid)
                    .WithGovernorId("GOV001")
                    .WithFirstName("Test")
                    .WithLastName("Governor 1")
                    .WithTitle("Mr")
                    .WithRole("Trustee")
                    .WithRoleOrder(1)
                    .WithAppointingBody("Academy members")
                    .WithAppointmentStartDate(new DateOnly(2024, 1, 1))
                    .WithAppointmentEndDate(new DateOnly(2028, 1, 1))
                    .Build(),

                new GroupGovernorAggregateBuilder()
                    .WithGroupUid(groupUid)
                    .WithGovernorId("GOV002")
                    .WithFirstName("Test")
                    .WithLastName("Governor 2")
                    .WithTitle("Mrs")
                    .WithRole("Member")
                    .WithRoleOrder(2)
                    .WithAppointingBody("GB/board")
                    .WithAppointmentStartDate(new DateOnly(2025, 2, 1))
                    .WithAppointmentEndDate(new DateOnly(2029, 2, 1))
                    .Build(),

                new GroupGovernorAggregateBuilder()
                    .WithGroupUid(groupUid + 1) // does not match
                    .WithGovernorId("GOV002")
                    .WithFirstName("Test")
                    .WithLastName("Governor 2")
                    .WithTitle("Mrs")
                    .WithRole("Member")
                    .WithRoleOrder(2)
                    .WithAppointingBody("GB/board")
                    .WithAppointmentStartDate(new DateOnly(2025, 2, 1))
                    .WithAppointmentEndDate(new DateOnly(2029, 2, 1))
                    .Build(),
            ]
        };

        await DatabaseFixture.SeedAsync<IEnumerable<GroupAggregateSeedData>, GroupAggregates>(
            [seed],
            TestContext.Current.CancellationToken);

        GetGroupByGroupUidRequest request = new(GroupUid: groupUid.ToString());

        // Act
        UseCaseResponse<GroupReadModelResponse> result =
            await ExecuteUseCase<GetGroupByGroupUidRequest, GroupReadModelResponse>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Model.Group);
        Assert.Empty(result.Model.Group.Establishments);

        Assert.Collection(
            result.Model.Group.Governors,
            governor =>
            {
                Assert.Equal("GOV001", governor.Identifier);
                Assert.Equal("Test Governor 1", governor.FullName);
                Assert.Equal("Trustee", governor.Role);
                Assert.Equal(new DateOnly(2024, 1, 1), governor.StartDate);
                Assert.Equal(new DateOnly(2028, 1, 1), governor.EndDate);
                Assert.Equal("Mr", governor.Title);
                Assert.Equal("Academy members", governor.AppointedBy);
            },
            governor =>
            {
                Assert.Equal("GOV002", governor.Identifier);
                Assert.Equal("Test Governor 2", governor.FullName);
                Assert.Equal("Member", governor.Role);
                Assert.Equal(new DateOnly(2025, 2, 1), governor.StartDate);
                Assert.Equal(new DateOnly(2029, 2, 1), governor.EndDate);
                Assert.Equal("Mrs", governor.Title);
                Assert.Equal("GB/board", governor.AppointedBy);
            });
    }
}
