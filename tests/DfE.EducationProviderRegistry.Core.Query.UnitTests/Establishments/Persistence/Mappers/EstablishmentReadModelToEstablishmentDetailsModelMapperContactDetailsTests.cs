using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperContactDetailsTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperContactDetailsTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutWebsiteAndTelephoneNumber_ReturnsNullContactDetails()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithWebsite(null)
                .WithTelephoneNumber(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.ContactDetails);
    }

    [Fact]
    public void Map_WithoutWebsite_MapsTelephoneNumberAndDefaultsWebsite()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithWebsite(null)
                .WithTelephoneNumber("123456789")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.ContactDetails);
        Assert.Equal(string.Empty, result.ContactDetails.Website);
        Assert.Equal("123456789", result.ContactDetails.TelephoneNumber);
    }

    [Fact]
    public void Map_WithoutTelephoneNumber_MapsWebsiteAndDefaultsTelephoneNumber()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithWebsite("https://test.example")
                .WithTelephoneNumber(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.ContactDetails);
        Assert.Equal("https://test.example", result.ContactDetails.Website);
        Assert.Equal(string.Empty, result.ContactDetails.TelephoneNumber);
    }

    [Fact]
    public void Map_WithWebsiteAndTelephoneNumber_MapsContactDetails()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithWebsite("https://test.example")
                .WithTelephoneNumber("0123456789")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.ContactDetails);
        Assert.Equal("https://test.example", result.ContactDetails.Website);
        Assert.Equal("0123456789", result.ContactDetails.TelephoneNumber);
    }
}
