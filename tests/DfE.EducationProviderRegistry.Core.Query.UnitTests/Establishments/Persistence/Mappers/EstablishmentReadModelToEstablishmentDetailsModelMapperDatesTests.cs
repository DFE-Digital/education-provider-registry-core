using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperDatesTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperDatesTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutOpenedDate_MapsNullOpenedDate()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOpenedDate(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.OpenedDate);
    }

    [Fact]
    public void Map_WithOpenedDate_MapsOpenedDate()
    {
        // Arrange
        DateOnly openedDate = new(2020, 1, 2);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOpenedDate(openedDate)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(openedDate, result.OpenedDate);
    }

    [Fact]
    public void Map_WithoutClosedDate_MapsNullClosedDate()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithClosedDate(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.ClosedDate);
    }

    [Fact]
    public void Map_WithClosedDate_MapsClosedDate()
    {
        // Arrange
        DateOnly closedDate = new(2025, 3, 4);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithClosedDate(closedDate)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(closedDate, result.ClosedDate);
    }
}
