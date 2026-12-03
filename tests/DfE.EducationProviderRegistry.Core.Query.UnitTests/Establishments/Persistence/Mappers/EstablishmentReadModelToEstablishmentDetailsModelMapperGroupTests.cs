using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperGroupTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperGroupTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_NullGroupName_ReturnsNullGroup()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupName(null)
                .WithGroupCode("TRST")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Group);
    }

    [Fact]
    public void Map_NullGroupCode_ReturnsNullGroup()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupName("Test Group")
                .WithGroupCode(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Group);
    }

    [Fact]
    public void Map_WithGroupNameAndCode_MapsGroup()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupName("Test Group")
                .WithGroupUid(123L)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Group);
        Assert.Equal("Test Group", result.Group.name);
        Assert.Equal("123", result.Group.uid);
    }

    [Fact]
    public void Map_WithoutGroupTypeName_MapsNullGroupType()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupTypeName(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.GroupType);
    }

    [Fact]
    public void Map_WithGroupTypeName_MapsGroupType()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupTypeName("Multi-academy trust")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal("Multi-academy trust", result.GroupType);
    }

    [Fact]
    public void Map_WithoutGroupOpenDate_MapsNullGroupOpenDate()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupOpenDate(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.GroupOpenDate);
    }

    [Fact]
    public void Map_WithGroupOpenDate_MapsGroupOpenDate()
    {
        // Arrange
        DateOnly groupOpenDate = new(2018, 9, 1);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithGroupOpenDate(groupOpenDate)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(groupOpenDate, result.GroupOpenDate);
    }
}
