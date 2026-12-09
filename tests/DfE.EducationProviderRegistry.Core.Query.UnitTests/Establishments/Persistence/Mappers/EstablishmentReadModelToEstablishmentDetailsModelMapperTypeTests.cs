using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperTypeTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperTypeTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutEstablishmentTypeName_ReturnsNullType()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithEstablishmentTypeName(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Type);
    }

    [Fact]
    public void Map_WithEstablishmentTypeName_MapsType()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithEstablishmentTypeName("Community school")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Type);
        Assert.Equal("Community school", result.Type.Value);
    }
}
