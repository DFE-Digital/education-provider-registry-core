using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Groups.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Groups.Persistence;

public sealed class GroupGovernorAggregateToGovernorsMapperTests
{
    [Fact]
    public void Map_GivenNullInput_ShouldThrowArgumentNullException()
    {
        // Arrange
        GroupGovernorAggregateToGovernorsMapper sut = new();

        Func<IReadOnlyCollection<Governor>> act = () => sut.Map(null!);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Map_GivenEmptyInput_ShouldReturnEmptyCollection()
    {
        // Arrange
        GroupGovernorAggregateToGovernorsMapper sut = new();

        IEnumerable<GroupGovernorAggregate> input = [];

        // Act
        IReadOnlyCollection<Governor> result = sut.Map(input);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void Map_GivenGovernor_ShouldMapAllProperties()
    {
        // Arrange
        GroupGovernorAggregate governor =
            GroupGovernorAggregateBuilder.Create()
                .WithGovernorId("1548386")
                .WithFirstName("Simon")
                .WithLastName("Sanger-Anderson")
                .WithRole("Chair of Trustees")
                .WithRoleOrder(30)
                .WithTitle("Mr")
                .WithAppointingBody("Appointed by trustees")
                .WithAppointmentStartDate(new DateOnly(2016, 12, 5))
                .WithAppointmentEndDate(new DateOnly(2026, 8, 27))
                .Build();

        GroupGovernorAggregateToGovernorsMapper sut = new();

        // Act
        IReadOnlyCollection<Governor> result = sut.Map([governor]);

        // Assert
        Governor mappedGovernor = Assert.Single(result);

        Assert.Equal("1548386", mappedGovernor.Id.Value);
        Assert.Equal("Simon Sanger-Anderson", mappedGovernor.Name.Value);
        Assert.Equal("Chair of Trustees", mappedGovernor.Role);
        Assert.Equal(30, mappedGovernor.RoleOrder);
        Assert.Equal("Mr", mappedGovernor.Title);
        Assert.Equal("Appointed by trustees", mappedGovernor.AppointedBy);
        Assert.Equal(new DateOnly(2016, 12, 5), mappedGovernor.StartDate);
        Assert.Equal(new DateOnly(2026, 8, 27), mappedGovernor.EndDate);
    }

    [Fact]
    public void Map_GivenGovernorWithNoEndDate_ShouldMapNullEndDate()
    {
        // Arrange
        GroupGovernorAggregate governor =
            GroupGovernorAggregateBuilder.Create()
                .WithAppointmentEndDate(null)
                .Build();

        GroupGovernorAggregateToGovernorsMapper sut = new();

        // Act
        IReadOnlyCollection<Governor> result = sut.Map([governor]);

        // Assert
        Governor mappedGovernor = Assert.Single(result);

        Assert.Null(mappedGovernor.EndDate);
    }

    [Fact]
    public void Map_GivenMultipleGovernorRoles_ShouldMapAllGovernors()
    {
        // Arrange
        GroupGovernorAggregate chair = GroupGovernorAggregateBuilder.Create()
            .WithGovernorId("1000001")
            .WithRole("Chair of Trustees")
            .WithRoleOrder(30)
            .Build();

        GroupGovernorAggregate member = GroupGovernorAggregateBuilder.Create()
            .WithGovernorId("1000002")
            .WithRole("Member")
            .WithRoleOrder(50)
            .Build();

        GroupGovernorAggregate accountingOfficer = GroupGovernorAggregateBuilder.Create()
            .WithGovernorId("1000003")
            .WithRole("Accounting Officer")
            .WithRoleOrder(60)
            .Build();

        GroupGovernorAggregateToGovernorsMapper sut = new();

        // Act
        IReadOnlyCollection<Governor> result = sut.Map(
        [
            chair,
            member,
            accountingOfficer
        ]);

        // Assert
        Assert.Equal(3, result.Count);

        Assert.Contains(
            result,
            governor => governor.Id.Value == "1000001");

        Assert.Contains(
            result,
            governor => governor.Id.Value == "1000002");

        Assert.Contains(
            result,
            governor => governor.Id.Value == "1000003");
    }
}
