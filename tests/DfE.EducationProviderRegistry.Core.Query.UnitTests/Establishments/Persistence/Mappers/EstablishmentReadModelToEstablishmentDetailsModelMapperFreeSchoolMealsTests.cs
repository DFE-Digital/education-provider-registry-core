using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperFreeSchoolMealsTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperFreeSchoolMealsTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutFsmNumber_ReturnsNullFreeSchoolMeals()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithFsmNumber(null)
                .WithFsmPercentage(25.5m)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.FreeSchoolMeals);
    }

    [Fact]
    public void Map_WithoutFsmPercentage_ReturnsNullFreeSchoolMeals()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithFsmNumber(25)
                .WithFsmPercentage(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.FreeSchoolMeals);
    }

    [Fact]
    public void Map_WithFreeSchoolMealDetails_MapsFreeSchoolMeals()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithFsmNumber(25)
                .WithFsmPercentage(25.5m)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.FreeSchoolMeals);
        Assert.Equal(25, result.FreeSchoolMeals.Number);
        Assert.Equal(25.5m, result.FreeSchoolMeals.Percentage);
    }
}
