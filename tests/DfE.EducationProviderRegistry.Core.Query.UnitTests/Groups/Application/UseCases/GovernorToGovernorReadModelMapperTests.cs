using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Mappers;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Groups.Application.UseCases;

public sealed class GovernorToGovernorReadModelMapperTests
{
    [Fact]
    public void Map_Should_Return_Empty_When_Input_Is_Null()
    {
        // Arrange
        GovernorToGovernorReadModelMapper sut = new();

        // Act
        IReadOnlyCollection<GovernorReadModel> result = sut.Map(null!);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Map_Should_Return_Empty_When_Input_Is_Empty()
    {
        // Arrange
        GovernorToGovernorReadModelMapper sut = new();

        IEnumerable<Governor> input = [];

        // Act
        IReadOnlyCollection<GovernorReadModel> result = sut.Map(input);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Map_Should_Map_All_Properties()
    {
        // Arrange
        Governor governor = GovernorTestDoubles.CreateWith(
            id: "1234567",
            name: "Test Governor",
            role: "Chair of Trustees",
            roleOrder: 30,
            startDate: new DateOnly(2024, 1, 1),
            endDate: new DateOnly(2028, 1, 1),
            title: "Mr",
            appointedBy: "Appointed by trustees");

        GovernorToGovernorReadModelMapper sut = new();

        // Act
        IReadOnlyCollection<GovernorReadModel> result = sut.Map([governor]);

        // Assert
        GovernorReadModel readModel = Assert.Single(result);

        Assert.Equal(governor.Id.Value, readModel.Identifier);
        Assert.Equal(governor.Name.Value, readModel.FullName);
        Assert.Equal(governor.Role, readModel.Role);
        Assert.Equal(governor.StartDate, readModel.StartDate);
        Assert.Equal(governor.EndDate, readModel.EndDate);
        Assert.Equal(governor.Title, readModel.Title);
        Assert.Equal(governor.AppointedBy, readModel.AppointedBy);
    }

    [Fact]
    public void Map_Should_Order_By_RoleOrder()
    {
        // Arrange
        Governor member = GovernorTestDoubles.CreateWith(
            id: "member",
            role: "Member",
            roleOrder: 50);

        Governor trustee = GovernorTestDoubles.CreateWith(
            id: "trustee",
            role: "Trustee",
            roleOrder: 40);

        Governor chair = GovernorTestDoubles.CreateWith(
            id: "chair",
            role: "Chair of Trustees",
            roleOrder: 30);

        Governor accountingOfficer = GovernorTestDoubles.CreateWith(
            id: "accounting-officer",
            role: "Accounting Officer",
            roleOrder: 60);

        GovernorToGovernorReadModelMapper sut = new();

        // Act
        IReadOnlyCollection<GovernorReadModel> result = sut.Map(
        [
            accountingOfficer,
            member,
            trustee,
            chair
        ]);

        // Assert
        Assert.Collection(
        result,
        governor => Assert.Equal("chair", governor.Identifier),
        governor => Assert.Equal("trustee", governor.Identifier),
        governor => Assert.Equal("member", governor.Identifier),
        governor => Assert.Equal("accounting-officer", governor.Identifier));
    }

    [Fact]
    public void Map_Should_Map_All_Items()
    {
        // Arrange
        IReadOnlyCollection<Governor> governors =
        GovernorTestDoubles.Create(50);

        GovernorToGovernorReadModelMapper sut = new();

        // Act
        IReadOnlyCollection<GovernorReadModel> result = sut.Map(governors);

        // Assert
        Assert.Equal(governors.Count, result.Count);

        Assert.Equivalent(
        expected: governors.Select(governor => governor.Id.Value),
        actual: result.Select(governor => governor.Identifier));
    }
}
