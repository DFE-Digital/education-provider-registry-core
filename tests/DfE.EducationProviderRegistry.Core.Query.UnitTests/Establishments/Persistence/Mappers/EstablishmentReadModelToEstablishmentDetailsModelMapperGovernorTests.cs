using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperGovernorTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperGovernorTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutGovernors_ReturnsEmptyGovernorsCollection()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Empty(result.Governors!);
    }

    [Fact]
    public void Map_WithGovernors_MapsGovernors()
    {
        // Arrange
        IReadOnlyList<EstablishmentGovernorAggregate> governors =
            [.. EstablishmentGovernorAggregateTestDoubles.StubMany()];

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, governors);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(governors.Count, result.Governors!.Count());

        // Assert
        Assert.Equal(2, result.Governors!.Count());

        Assert.Contains(
            result.Governors!,
            g => g.Identifier.Value == governors[0].GovernorId);

        Assert.Contains(
            result.Governors!,
            g => g.Identifier.Value == governors[1].GovernorId);
    }
}
