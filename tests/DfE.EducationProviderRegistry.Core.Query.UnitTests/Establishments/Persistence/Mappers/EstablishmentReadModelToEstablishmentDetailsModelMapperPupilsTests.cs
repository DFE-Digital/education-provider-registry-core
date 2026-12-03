using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperPupilsTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperPupilsTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutNumberOfPupils_ReturnsNullPupils()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithNumberOfPupils(null)
                .WithNumberOfBoys(60)
                .WithNumberOfGirls(40)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Pupils);
    }

    [Fact]
    public void Map_WithoutNumberOfBoysOrGirls_DefaultsCountsToZero()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithNumberOfPupils(100)
                .WithNumberOfBoys(null)
                .WithNumberOfGirls(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Pupils);
        Assert.Equal(100, result.Pupils.Value.Total);
        Assert.Equal(0, result.Pupils.Value.Boys);
        Assert.Equal(0, result.Pupils.Value.Girls);
    }

    [Fact]
    public void Map_WithoutNumberOfBoys_DefaultsBoysToZero()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithNumberOfPupils(100)
                .WithNumberOfBoys(null)
                .WithNumberOfGirls(40)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Pupils);
        Assert.Equal(100, result.Pupils.Value.Total);
        Assert.Equal(0, result.Pupils.Value.Boys);
        Assert.Equal(40, result.Pupils.Value.Girls);
    }

    [Fact]
    public void Map_WithoutNumberOfGirls_DefaultsGirlsToZero()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithNumberOfPupils(100)
                .WithNumberOfBoys(60)
                .WithNumberOfGirls(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Pupils);
        Assert.Equal(100, result.Pupils.Value.Total);
        Assert.Equal(60, result.Pupils.Value.Boys);
        Assert.Equal(0, result.Pupils.Value.Girls);
    }

    [Fact]
    public void Map_WithPupilNumbers_MapsPupils()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithNumberOfPupils(100)
                .WithNumberOfBoys(60)
                .WithNumberOfGirls(40)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Pupils);
        Assert.Equal(100, result.Pupils.Value.Total);
        Assert.Equal(60, result.Pupils.Value.Boys);
        Assert.Equal(40, result.Pupils.Value.Girls);
    }
}
