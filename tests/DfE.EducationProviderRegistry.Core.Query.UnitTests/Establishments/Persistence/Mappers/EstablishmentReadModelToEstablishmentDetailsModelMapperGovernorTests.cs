using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Persistence.Mappers;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.UnitTests.Establishments.Persistence.Mappers;

public sealed class EstablishmentReadModelToEstablishmentDetailsModelMapperGovernorsTests
{
    private readonly EstablishmentReadModelToEstablishmentDetailsModelMapper _mapper = new();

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
    public void Map_WithGovernors_MapsAllGovernors()
    {
        // Arrange
        EstablishmentGovernorAggregate governor1 =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV001")
                .Build();

        EstablishmentGovernorAggregate governor2 =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV002")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor1, governor2]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        Assert.Equal(2, result.Governors!.Count());
    }

    [Fact]
    public void Map_WithGovernor_MapsIdentifier()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithGovernorId("GOV001")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("GOV001", resultGovernor.Identifier.Value);
    }

    [Fact]
    public void Map_WithNullGovernorTitle_MapsNullTitle()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithTitle(null)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Null(resultGovernor.Title);
    }

    [Fact]
    public void Map_WithGovernorTitle_MapsTitle()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithTitle("Dr")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("Dr", resultGovernor.Title);
    }

    [Fact]
    public void Map_WithNullGovernorFirstName_MapsNullFirstname()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithFirstName(null)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Null(resultGovernor.Firstname);
    }

    [Fact]
    public void Map_WithGovernorFirstName_MapsFirstname()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithFirstName("Jane")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("Jane", resultGovernor.Firstname);
    }

    [Fact]
    public void Map_WithGovernorLastName_MapsLastname()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithLastName("Smith")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("Smith", resultGovernor.Lastname);
    }

    [Fact]
    public void Map_WithGovernorRole_MapsRole()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithRole("Trustee")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("Trustee", resultGovernor.Role);
    }

    [Fact]
    public void Map_WithGovernorRoleOrder_MapsRoleOrder()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithRoleOrder(10)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal(10, resultGovernor.RoleOrder);
    }

    [Fact]
    public void Map_WithNullGovernorAppointingBody_MapsNullAppointedBy()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithAppointingBody(null)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Null(resultGovernor.AppointedBy);
    }

    [Fact]
    public void Map_WithGovernorAppointingBody_MapsAppointedBy()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithAppointingBody("Members")
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal("Members", resultGovernor.AppointedBy);
    }

    [Fact]
    public void Map_WithGovernorAppointmentStartDate_MapsStartDate()
    {
        // Arrange
        DateOnly appointmentStartDate = new(2024, 1, 2);

        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithAppointmentStartDate(appointmentStartDate)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal(appointmentStartDate, resultGovernor.StartDate);
    }

    [Fact]
    public void Map_WithNullGovernorAppointmentEndDate_MapsNullEndDate()
    {
        // Arrange
        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithAppointmentEndDate(null)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Null(resultGovernor.EndDate);
    }

    [Fact]
    public void Map_WithGovernorAppointmentEndDate_MapsEndDate()
    {
        // Arrange
        DateOnly appointmentEndDate = new(2026, 1, 2);

        EstablishmentGovernorAggregate governor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithAppointmentEndDate(appointmentEndDate)
                .Build();

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .Build();

        EstablishmentReadModel input =
            new(establishment, [governor]);

        // Act
        EstablishmentDetailsModel result =
            _mapper.Map(input);

        // Assert
        GovernorModel resultGovernor =
            Assert.Single(result.Governors!);

        Assert.Equal(appointmentEndDate, resultGovernor.EndDate);
    }
}
