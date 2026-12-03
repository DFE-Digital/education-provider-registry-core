using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperSenTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperSenTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutSenProvision_MapsNullSenProvision()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSenProvision(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.SenProvision);
    }

    [Fact]
    public void Map_WithSenProvision_MapsSenProvision()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSenProvision("Resourced provision")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal("Resourced provision", result.SenProvision);
    }

    [Fact]
    public void Map_WithoutSenProvisions_MapsEmptySenProvisions()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSen([])
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.SenProvisions);
        Assert.Empty(result.SenProvisions!);
    }

    [Fact]
    public void Map_WithSenProvisions_MapsSenProvisions()
    {
        // Arrange
        string[] sen =
        [
            "Autistic spectrum disorder",
        "Visual impairment"
        ];

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSen(sen)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(sen, result.SenProvisions);
    }
}
