using System;
using System.Collections.Generic;
using System.Text;
using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperLocalAuthorityTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperLocalAuthorityTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithLocalAuthorityCodeAndName_MapsLocalAuthority()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithLocalAuthorityName("Test Authority")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.LocalAuthority);
        Assert.Equal("Test Authority", result.LocalAuthority.Name);
        Assert.Equal(123, result.LocalAuthority.Code);
    }

    [Fact]
    public void Map_WithoutLocalAuthorityCode_ReturnsNullLocalAuthority()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(null)
                .WithLocalAuthorityName("Test Authority")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.LocalAuthority);
    }

    [Fact]
    public void Map_WithoutLocalAuthorityName_ReturnsNullLocalAuthority()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithLocalAuthorityCode(123)
                .WithLocalAuthorityName(null!)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.LocalAuthority);
    }
}
