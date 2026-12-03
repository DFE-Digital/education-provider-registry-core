using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperOfstedTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper;

    public EstablishmentReadModelToEstablishmentDetailsModelMapperOfstedTests()
    {
        _mapper = new();
    }

    [Fact]
    public void Map_WithoutOfstedDetails_ReturnsNullOfsted()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOfstedInspectionDate(null)
                .WithOfstedReportUrl(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Null(result.Ofsted);
    }

    [Fact]
    public void Map_WithoutOfstedInspectionDate_MapsReportUrl()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOfstedInspectionDate(null)
                .WithOfstedReportUrl("https://ofsted.example/report")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Ofsted);
        Assert.Null(result.Ofsted.InspectionDate);
        Assert.Equal(
            "https://ofsted.example/report",
            result.Ofsted.ReportUrl);
    }

    [Fact]
    public void Map_WithoutOfstedReportUrl_MapsInspectionDate()
    {
        // Arrange
        DateOnly inspectionDate = new(2024, 1, 1);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOfstedInspectionDate(inspectionDate)
                .WithOfstedReportUrl(null)
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Ofsted);
        Assert.Equal(inspectionDate, result.Ofsted.InspectionDate);
        Assert.Null(result.Ofsted.ReportUrl);
    }

    [Fact]
    public void Map_WithOfstedDetails_MapsOfsted()
    {
        // Arrange
        DateOnly inspectionDate = new(2024, 1, 1);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithOfstedInspectionDate(inspectionDate)
                .WithOfstedReportUrl("https://ofsted.example/report")
                .Build();

        EstablishmentReadModel input =
            new(establishment, []);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.NotNull(result.Ofsted);
        Assert.Equal(inspectionDate, result.Ofsted.InspectionDate);
        Assert.Equal(
            "https://ofsted.example/report",
            result.Ofsted.ReportUrl);
    }
}
