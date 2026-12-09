using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Groups.Application.Model;

public sealed class GroupCompositionTests
{
    [Fact]
    public void Constructor_WhenOptionalCollectionsAreNull_SetsEmptyCollections()
    {
        // Arrange

        // Act
        GroupComposition result = new(
            governors: null,
            establishments: null);

        // Assert
        Assert.Empty(result.Governors);
        Assert.Empty(result.Establishments);
    }

    [Fact]
    public void Constructor_WhenCollectionsProvided_AssignsValues()
    {
        // Arrange
        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(2);

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.Create(2);

        // Act
        GroupComposition result = new(
            governors,
            establishments);

        // Assert
        Assert.Equal(governors, result.Governors);
        Assert.Equal(establishments, result.Establishments);
    }

    [Fact]
    public void Constructor_WhenCollectionsProvided_CreatesCopies()
    {
        // Arrange
        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(2);

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.Create(2);

        // Act
        GroupComposition result = new(
            governors,
            establishments);

        // Assert
        Assert.NotSame(governors, result.Governors);
        Assert.NotSame(establishments, result.Establishments);
    }

    [Fact]
    public void Equals_WhenOtherIsNull_ReturnsFalse()
    {
        // Arrange
        GroupComposition composition = GroupCompositionTestDoubles.Create(
            GovernorTestDoubles.Create(),
            EstablishmentTestDoubles.Create());

        // Act
        bool result = composition.Equals(null);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Equals_WhenAllCollectionsMatch_ReturnsTrue()
    {
        // Arrange
        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(1);

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.CreateWith(
                (
                    Id: "1234567",
                    Name: "Governor A",
                    Role: "Trustee",
                    RoleOrder: 40,
                    StartDate: new DateOnly(2020, 01, 01)));

        GroupComposition left = GroupCompositionTestDoubles.Create(
            governors,
            establishments);

        GroupComposition right = GroupCompositionTestDoubles.Create(
            governors,
            establishments);

        // Act
        bool result = left.Equals(right);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Equals_WhenEstablishmentsDiffer_ReturnsFalse()
    {
        // Arrange
        IReadOnlyCollection<Establishment> leftEstablishments =
            EstablishmentTestDoubles.Create(1);

        IReadOnlyCollection<Establishment> rightEstablishments =
            EstablishmentTestDoubles.Create(2);

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.Create();

        GroupComposition left = new(
            governors,
            leftEstablishments);

        GroupComposition right = new(
            governors,
            rightEstablishments);

        // Act
        bool result = left.Equals(right);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Equals_WhenGovernorsDiffer_ReturnsFalse()
    {
        // Arrange
        GroupComposition left = new(
            GovernorTestDoubles.CreateWith(
                (
                    Id: "1111111",
                    Name: "Governor A",
                    Role: "Trustee",
                    RoleOrder: 40,
                    StartDate: new DateOnly(2020, 01, 01))),
            EstablishmentTestDoubles.Create());

        GroupComposition right = new(
            GovernorTestDoubles.CreateWith(
                (
                    Id: "2222222",
                    Name: "Governor B",
                    Role: "Trustee",
                    RoleOrder: 40,
                    StartDate: new DateOnly(2020, 01, 01))),
            EstablishmentTestDoubles.Create());

        // Act
        bool result = left.Equals(right);

        // Assert
        Assert.False(result);
    }
}
