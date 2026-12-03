using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperHeadteacherTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperHeadteacherTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutHeadteacherName_MapsNullHeadteacher()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithHeadteacherName(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Headteacher);
    }

    [Fact]
    public void Map_WithHeadteacherName_MapsHeadteacher()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithHeadteacherName("Jane Smith")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal("Jane Smith", result.Headteacher);
    }
}
