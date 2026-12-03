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
    public void Map_WithWebsiteAndTelephone_MapsContactDetails()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithWebsite("www.test.com")
                .WithTelephoneNumber("0123456789")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.ContactDetails);
        Assert.Equal("www.test.com", result.ContactDetails.Website);
        Assert.Equal("0123456789", result.ContactDetails.TelephoneNumber);
    }

    [Fact]
    public void Map_WithoutWebsiteAndTelephone_ReturnsNullContactDetails()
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
}
