using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperAddressTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperAddressTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutAddressDetails_ReturnsNullAddress()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSiteName(null)
                .WithAddressLine1(null)
                .WithTown(null)
                .WithCounty(null)
                .WithPostcode(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Address);
    }

    [Fact]
    public void Map_WithPartialAddressDetails_MapsNullFieldsToEmptyStrings()
    {
        // Arrange
        EstablishmentAggregate establishment =
        EstablishmentAggregateBuilder.Create()
            .WithSiteName("Main Site")
            .WithAddressLine1(null)
            .WithAddressLine2(null)
            .WithTown(null)
            .WithCounty(null)
            .WithPostcode(null)
            .Build();

        EstablishmentReadModel input = new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
        _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Address);
        Assert.Equal("Main Site", result.Address.Name);
        Assert.Equal(string.Empty, result.Address.AddressLine1);
        Assert.Equal(string.Empty, result.Address.AddressLine2);
        Assert.Equal(string.Empty, result.Address.Town);
        Assert.Equal(string.Empty, result.Address.County);
        Assert.Equal(string.Empty, result.Address.Postcode);
    }

    [Fact]
    public void Map_WithAddressDetails_MapsAddress()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithSiteName("Main Site")
                .WithAddressLine1("1 High Street")
                .WithTown("Retford")
                .WithCounty("Nottinghamshire")
                .WithPostcode("DN22 1AA")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Address);
        Assert.Equal("Main Site", result.Address.Name);
        Assert.Equal("1 High Street", result.Address.AddressLine1);
        Assert.Equal("Retford", result.Address.Town);
        Assert.Equal("Nottinghamshire", result.Address.County);
        Assert.Equal("DN22 1AA", result.Address.Postcode);
    }
}
