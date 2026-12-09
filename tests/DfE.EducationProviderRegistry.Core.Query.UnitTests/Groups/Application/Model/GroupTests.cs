using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Shared;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Groups.Application.Model;

public sealed class GroupTests
{
    [Fact]
    public void Constructor_WhenGroupIdentitysNull_ThrowsArgumentNullException()
    {
        // Arrange
        Func<Group> construct = () => CreateSut(
            id: null!,
            externalIds: GroupExternalIdentifiersTestDoubles.Create(),
            composition: GroupCompositionTestDoubles.Create(),
            characteristics: GroupCharacteristicsTestDoubles.Create());

        // Act & Assert
        Assert.ThrowsAny<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_WhenGroupExternalIdentifier_IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Func<Group> construct = () => CreateSut(
            id: GroupIdentityTestDoubles.Create(),
            externalIds: null!,
            composition: GroupCompositionTestDoubles.Create(),
            characteristics: GroupCharacteristicsTestDoubles.Create());

        // Act & Assert
        Assert.ThrowsAny<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_WhenGroupsComposition_IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Func<Group> construct = () => CreateSut(
            id: GroupIdentityTestDoubles.Create(),
            externalIds: GroupExternalIdentifiersTestDoubles.Create(),
            composition: null!,
            characteristics: GroupCharacteristicsTestDoubles.Create());

        // Act & Assert
        Assert.ThrowsAny<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_WhenCharacteristics_IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Func<Group> construct = () => CreateSut(
            id: GroupIdentityTestDoubles.Create(),
            externalIds: GroupExternalIdentifiersTestDoubles.Create(),
            composition: GroupCompositionTestDoubles.Create(),
            characteristics: null!);

        // Act & Assert
        Assert.ThrowsAny<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_WhenValidArguments_SetsProperties()
    {
        // Arrange
        GroupIdentity identity = GroupIdentityTestDoubles.Create();

        GroupExternalIdentifiers externalIds =
            GroupExternalIdentifiersTestDoubles.Create();

        GroupComposition composition =
            GroupCompositionTestDoubles.Create(
                governors: GovernorTestDoubles.Create(9),
                establishments: EstablishmentTestDoubles.Create(7));

        GroupCharacteristics characteristics =
            GroupCharacteristicsTestDoubles.Create();

        // Act
        Group result = CreateValidSut(
            id: identity,
            externalIds: externalIds,
            composition: composition,
            characteristics: characteristics);

        // Assert
        Assert.Equal(identity.Id, result.GroupId);
        Assert.Equal(identity.Uid, result.GroupUID);
        Assert.Same(externalIds.Ukprn, result.Ukprn);
        Assert.Same(externalIds.CompaniesHouseId, result.CompaniesHouseId);

        Assert.Same(composition.Establishments, result.Establishments);
        Assert.Same(composition.Governors, result.Governors);
    }

    [Fact]
    public void Equality_WhenAllPropertiesEqual_ShouldBeEqual()
    {
        // Arrange
        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(1);

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.Create(1);

        Group left = CreateValidSut(
            composition: GroupCompositionTestDoubles.Create(
                governors: governors,
                establishments: establishments));

        Group right = CreateValidSut(
            composition: GroupCompositionTestDoubles.Create(
                governors: governors,
                establishments: establishments));

        // Act & Assert
        Assert.Equal(left, right);
    }

    [Fact]
    public void Equality_WhenCollectionsAreDifferent_ShouldNotBeEqual()
    {
        // Arrange
        IReadOnlyCollection<Governor> leftGovernors =
        [
            GovernorTestDoubles.CreateWith(
                id: "1111111")
        ];

        IReadOnlyCollection<Governor> rightGovernors =
        [
            GovernorTestDoubles.CreateWith(
                id: "2222222")
        ];

        Group left = CreateValidSut(
            composition: GroupCompositionTestDoubles.Create(
                governors: leftGovernors));

        Group right = CreateValidSut(
            composition: GroupCompositionTestDoubles.Create(
                governors: rightGovernors));

        // Act & Assert
        Assert.NotEqual(left, right);
    }

    [Fact]
    public void Equality_WhenGroupIdentityDiffers_ShouldNotBeEqual()
    {
        // Arrange
        Group left = CreateValidSut(
            id: GroupIdentityTestDoubles.Create(
                GroupIdTestDoubles.Create("group-1"),
                GroupUIDTestDoubles.Create(1)));

        Group right = CreateValidSut(
            id: GroupIdentityTestDoubles.Create(
                GroupIdTestDoubles.Create("group-2"),
                GroupUIDTestDoubles.Create(1)));

        // Act & Assert
        Assert.NotEqual(left, right);
    }

    [Fact]
    public void Equality_WhenGroupIsNull_ShouldNotBeEqual()
    {
        // Arrange
        Group left = CreateValidSut();
        Group? right = null;

        // Act & Assert
        Assert.NotEqual(left, right);
    }

    [Fact]
    public void GetHashCode_WhenEqual_ShouldReturnSameValue()
    {
        // Arrange
        GroupIdentity identity = new(
            GroupUIDTestDoubles.Create(),
            GroupIdTestDoubles.Stub());

        GroupExternalIdentifiers externalIds =
            GroupExternalIdentifiersTestDoubles.Create();

        IReadOnlyCollection<Governor> governors =
            GovernorTestDoubles.Create(9);

        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(13);

        GroupComposition composition =
            GroupCompositionTestDoubles.Create(
                governors: governors,
                establishments: establishments);

        Group left = CreateValidSut(
            identity,
            externalIds: externalIds,
            composition);

        Group right = CreateValidSut(
            identity,
            externalIds: externalIds,
            composition);

        // Act
        int leftHash = left.GetHashCode();
        int rightHash = right.GetHashCode();

        // Assert
        Assert.Equal(leftHash, rightHash);
    }

    private static Group CreateSut(
        GroupIdentity id,
        GroupExternalIdentifiers externalIds,
        GroupComposition composition,
        GroupCharacteristics characteristics)
    {
        return new Group(
            id,
            externalIds,
            composition,
            characteristics);
    }

    private static Group CreateValidSut(
        GroupIdentity? id = null,
        GroupExternalIdentifiers? externalIds = null,
        GroupComposition? composition = null,
        GroupCharacteristics? characteristics = null)
    {
        return CreateSut(
            id ?? GroupIdentityTestDoubles.Stub(),
            externalIds ??
                new(
                    UkprnTestDoubles.Stub(),
                    CompaniesHouseIdTestDoubles.Stub()),
            composition ?? GroupCompositionTestDoubles.Create(),
            characteristics ?? GroupCharacteristicsTestDoubles.Create());
    }
}
