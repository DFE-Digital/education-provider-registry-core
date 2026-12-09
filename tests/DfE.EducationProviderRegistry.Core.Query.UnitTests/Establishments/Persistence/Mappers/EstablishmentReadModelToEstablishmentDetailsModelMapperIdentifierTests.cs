using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperIdentifierTests
{
    private const string VALID_ESTABLISHMENT_NUMBER = "4567";
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperIdentifierTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutLocalAuthorityCode_DoesNotMapDfeNumber()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(null)
                .WithEstablishmentNumber(VALID_ESTABLISHMENT_NUMBER)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Identifiers.DfENumber);
    }

    [Fact]
    public void Map_WithoutEstablishmentNumber_DoesNotMapDfeNumber()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithEstablishmentNumber(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Identifiers.DfENumber);
    }

    [Fact]
    public void Map_WithInvalidEstablishmentNumber_ThrowsArgumentException()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithEstablishmentNumber("INVALID")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        Action map = () => _mapper.Map(input);

        // Assert
        Assert.Throws<ArgumentException>(map);
    }

    [Fact]
    public void Map_WithInvalidLocalAuthorityCode_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(-1)
                .WithEstablishmentNumber(VALID_ESTABLISHMENT_NUMBER)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        Action map = () => _mapper.Map(input);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(map);
    }

    [Fact]
    public void Map_WithLocalAuthorityCodeAndEstablishmentNumber_MapsDfeNumber()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithEstablishmentNumber(VALID_ESTABLISHMENT_NUMBER)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(
            "123/4567",
            result.Identifiers.DfENumber);
    }
}
