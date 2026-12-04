using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Groups.Persistence;
using DfE.EducationProviderRegistry.Core.Query.Groups.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using Moq;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Application.Infrastructure;

public sealed class GroupMappingContextToGroupMapperTests
{
    [Fact]
    public void Constructor_Should_Throw_When_EstablishmentMapper_Is_Null()
    {
        // Arrange
        Func<GroupMappingContextToGroupMapper> construct = () =>
            new(
                null!,
                CreateGovernorMapperMock().Object);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(construct);
    }

    [Fact]
    public void Constructor_Should_Throw_When_GovernorMapper_Is_Null()
    {
        // Arrange
        Func<GroupMappingContextToGroupMapper> construct = () =>
            new(
                CreateEstablishmentMapperMock().Object,
                null!);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(construct);
    }

    [Fact]
    public void Map_Should_Throw_When_Input_Is_Null()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        Func<Group> act = () => sut.Map(null!);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void Map_Should_Map_Identity()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithGroupId("TR001")
            .WithGroupUid(12345)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal("TR001", result.GroupId!.Value);
        Assert.Equal(12345, result.GroupUID.Value);
    }

    [Fact]
    public void Map_Should_Map_Null_GroupId()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithGroupId(null)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Null(result.GroupId);
    }

    [Fact]
    public void Map_Should_Map_ExternalIdentifiers()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithUkprn("10000001")
            .WithCompaniesHouseNumber("COMP123")
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal("10000001", result.Ukprn!.Value);
        Assert.Equal("COMP123", result.CompaniesHouseId!.Value);
    }

    [Fact]
    public void Map_Should_Map_Null_CompaniesHouseId()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithCompaniesHouseNumber(null)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Null(result.CompaniesHouseId);
    }

    [Fact]
    public void Map_Should_Map_Null_Ukprn()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithUkprn(null)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Null(result.Ukprn);
    }

    [Fact]
    public void Map_Should_Map_Composition()
    {
        // Arrange
        IReadOnlyCollection<Establishment> establishments =
            EstablishmentTestDoubles.Create(3);

        IReadOnlyCollection<Governor> governors =
        [
            GovernorTestDoubles.CreateWith(
                id: "1000205",
                name: "David Evans",
                role: "Member",
                roleOrder: 50,
                startDate: new DateOnly(2016, 12, 5),
                endDate: new DateOnly(2028, 8, 27),
                title: "Mr",
                appointedBy: "Appointed by academy members"),

            GovernorTestDoubles.CreateWith(
                id: "1548386",
                name: "Simon Sanger-Anderson",
                role: "Chair of Trustees",
                roleOrder: 30,
                startDate: new DateOnly(2016, 12, 5),
                endDate: new DateOnly(2026, 8, 27),
                title: "Mr",
                appointedBy: "Appointed by trustees")
        ];

        Mock<
            IMapper<
                IEnumerable<GroupEstablishmentAggregate>,
                IReadOnlyCollection<Establishment>>> establishmentMapper =
            CreateEstablishmentMapperMock(establishments);

        Mock<
            IMapper<
                IEnumerable<GroupGovernorAggregate>,
                IReadOnlyCollection<Governor>>> governorMapper =
            CreateGovernorMapperMock(governors);

        GroupMappingContextToGroupMapper sut = new(
            establishmentMapper.Object,
            governorMapper.Object);

        GroupAggregate group = GroupAggregateBuilder.Create()
            .Build();

        GroupEstablishmentAggregate[] establishmentAggregates =
        [
            new(),
            new(),
            new()
        ];

        GroupGovernorAggregate[] governorAggregates =
        [
            new(),
            new()
        ];

        GroupMappingContext input = CreateMappingContext(
            group,
            establishmentAggregates,
            governorAggregates);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal(establishments, result.Establishments);
        Assert.Equal(governors, result.Governors);
    }

    [Fact]
    public void Map_Should_Call_EstablishmentMapper()
    {
        // Arrange
        GroupEstablishmentAggregate[] establishmentAggregates =
        [
            new(),
            new()
        ];

        Mock<
            IMapper<
                IEnumerable<GroupEstablishmentAggregate>,
                IReadOnlyCollection<Establishment>>> establishmentMapper =
            CreateEstablishmentMapperMock();

        GroupMappingContextToGroupMapper sut = new(
            establishmentMapper.Object,
            CreateGovernorMapperMock().Object);

        GroupAggregate group = GroupAggregateBuilder.Create()
            .Build();

        GroupMappingContext input = CreateMappingContext(
            group,
            establishmentAggregates);

        // Act
        sut.Map(input);

        // Assert
        establishmentMapper.VerifyMapperCalledWith(establishmentAggregates);
    }

    [Fact]
    public void Map_Should_Call_GovernorMapper()
    {
        // Arrange
        GroupGovernorAggregate[] governorAggregates =
        [
            new(),
            new()
        ];

        Mock<
            IMapper<
                IEnumerable<GroupGovernorAggregate>,
                IReadOnlyCollection<Governor>>> governorMapper =
            CreateGovernorMapperMock();

        GroupMappingContextToGroupMapper sut = new(
            CreateEstablishmentMapperMock().Object,
            governorMapper.Object);

        GroupAggregate group = GroupAggregateBuilder.Create()
            .Build();

        GroupMappingContext input = CreateMappingContext(
            group,
            governors: governorAggregates);

        // Act
        sut.Map(input);

        // Assert
        governorMapper.VerifyMapperCalledWith(governorAggregates);
    }

    [Fact]
    public void Map_Should_Map_GroupType()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithTypeName("Federation")
            .WithTypeCode("01")
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal("Federation", result.GroupType.Name);
        Assert.Equal("01", result.GroupType.Code.Value);
    }

    [Fact]
    public void Map_Should_Map_Null_Status_When_No_Status_Label_Is_Present()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithStatus(
                label: null,
                effectiveDate: null,
                openedDate: null,
                closedDate: null)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Null(result.Status);
    }

    [Fact]
    public void Map_Should_Map_Status()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithStatus(
                label: "Open",
                effectiveDate: null,
                closedDate: null,
                openedDate: new DateOnly(2020, 10, 10))
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.NotNull(result.Status);
        Assert.Equal("Open", result.Status.Label);
        Assert.Equal(
            new DateOnly(2020, 10, 10),
            result.Status.OpenedDate);
    }

    [Fact]
    public void Map_Should_Map_Null_Address_Values_As_Empty_Strings()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithSiteName(null)
            .WithAddressLine1(null)
            .WithAddressLine2(null)
            .WithTown(null)
            .WithCounty(null)
            .WithPostcode(null)
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal(string.Empty, result.Address.Name);
        Assert.Equal(string.Empty, result.Address.AddressLine1);
        Assert.Equal(string.Empty, result.Address.AddressLine2);
        Assert.Equal(string.Empty, result.Address.Town);
        Assert.Equal(string.Empty, result.Address.County);
        Assert.Equal(string.Empty, result.Address.Postcode);
    }

    [Fact]
    public void Map_Should_Map_Address()
    {
        // Arrange
        GroupMappingContextToGroupMapper sut = CreateSut();

        GroupAggregate group = GroupAggregateBuilder.Create()
            .WithSiteName("Head Office")
            .WithAddressLine1("Line 1")
            .WithAddressLine2("Line 2")
            .WithTown("Town")
            .WithCounty("County")
            .WithPostcode("AB1 2CD")
            .Build();

        GroupMappingContext input = CreateMappingContext(group);

        // Act
        Group result = sut.Map(input);

        // Assert
        Assert.Equal("Head Office", result.Address.Name);
        Assert.Equal("Line 1", result.Address.AddressLine1);
        Assert.Equal("Line 2", result.Address.AddressLine2);
        Assert.Equal("Town", result.Address.Town);
        Assert.Equal("County", result.Address.County);
        Assert.Equal("AB1 2CD", result.Address.Postcode);
    }

    private static GroupMappingContextToGroupMapper CreateSut()
    {
        return new(
            CreateEstablishmentMapperMock().Object,
            CreateGovernorMapperMock().Object);
    }

    private static GroupMappingContext CreateMappingContext(
        GroupAggregate group,
        IReadOnlyCollection<GroupEstablishmentAggregate>? establishments = null,
        IReadOnlyCollection<GroupGovernorAggregate>? governors = null)
    {
        return new(
            group,
            establishments ?? [],
            governors ?? []);
    }

    private static Mock<
        IMapper<
            IEnumerable<GroupEstablishmentAggregate>,
            IReadOnlyCollection<Establishment>>>
        CreateEstablishmentMapperMock(
            IReadOnlyCollection<Establishment>? mapOut = null)
    {
        return IMapperTestDouble.Map<
            IEnumerable<GroupEstablishmentAggregate>,
            IReadOnlyCollection<Establishment>>(
                mapOut ?? []);
    }

    private static Mock<
        IMapper<
            IEnumerable<GroupGovernorAggregate>,
            IReadOnlyCollection<Governor>>>
        CreateGovernorMapperMock(
            IReadOnlyCollection<Governor>? mapOut = null)
    {
        return IMapperTestDouble.Map<
            IEnumerable<GroupGovernorAggregate>,
            IReadOnlyCollection<Governor>>(
                mapOut ?? []);
    }
}
