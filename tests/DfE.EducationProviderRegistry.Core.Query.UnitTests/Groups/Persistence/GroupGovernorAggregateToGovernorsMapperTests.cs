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
        GroupGovernorAggregate governor = GroupGovernorAggregateTestDoubles.CreateWith(
            governorId: "1548386",
            firstName: "Simon",
            lastName: "Sanger-Anderson",
            role: "Chair of Trustees",
            roleOrder: 30,
            title: "Mr",
            appointingBody: "Appointed by trustees",
            appointmentStartDate: new DateOnly(2016, 12, 5),
            appointmentEndDate: new DateOnly(2026, 8, 27));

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
        GroupGovernorAggregate governor = GroupGovernorAggregateTestDoubles.CreateWith(
            appointmentEndDate: null);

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
        GroupGovernorAggregate chair = GroupGovernorAggregateTestDoubles.CreateWith(
            governorId: "1000001",
            role: "Chair of Trustees",
            roleOrder: 30);

        GroupGovernorAggregate member = GroupGovernorAggregateTestDoubles.CreateWith(
            governorId: "1000002",
            role: "Member",
            roleOrder: 50);

        GroupGovernorAggregate accountingOfficer = GroupGovernorAggregateTestDoubles.CreateWith(
            governorId: "1000003",
            role: "Accounting Officer",
            roleOrder: 60);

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
