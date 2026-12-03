using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperIdentifierTests
{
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
                .WithEstablishmentNumber("4567")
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
    public void Map_WithLocalAuthorityCodeAndEstablishmentNumber_MapsDfeNumber()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithEstablishmentNumber("4567")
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
