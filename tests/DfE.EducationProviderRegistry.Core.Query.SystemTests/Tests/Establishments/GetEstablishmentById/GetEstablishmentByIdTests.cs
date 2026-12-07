using DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Establishments.Application.UseCases.GetEstablishmentByUrn;
using DfE.EducationProviderRegistry.Core.Query.Shared;
using DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Establishments.Extensions;
using DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Establishments.GetEstablishmentByUrn;

public sealed class GetEstablishmentByUrnTests : UseCaseIntegrationTestBase
{
    private const string Urn = "123456";

    public GetEstablishmentByUrnTests(IServiceProvider testServicesProvider)
        : base(testServicesProvider)
    {
    }

    protected override void ConfigureApplicationServices(
        IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddGetEstablishments(configuration);
    }

    [Fact]
    public async Task Returns_Identifiers()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithUkprn("12345678")
                .WithEstablishmentNumber("1234")
                .WithLocalAuthorityCode(801)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal(Urn, result.Identifiers.Urn);
        Assert.Equal("12345678", result.Identifiers.Ukprn);
        Assert.Equal("801/1234", result.Identifiers.DfENumber);
    }

    [Fact]
    public async Task Returns_Name()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithName("Test School")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("Test School", result.Name.Value);
    }

    [Fact]
    public async Task Returns_Status()
    {
        // Arrange
        DateOnly statusDate = new(2026, 1, 2);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithStatusCode(EstablishmentStatus.Open)
                .WithStatusDate(statusDate)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Status);
        Assert.Equal(EstablishmentStatus.Open, result.Status.Status);
        Assert.Equal(statusDate, result.Status.EffectiveDate);
    }

    [Fact]
    public async Task Returns_EstablishmentDates()
    {
        // Arrange
        DateOnly openedDate = new(2001, 9, 1);
        DateOnly closedDate = new(2025, 8, 31);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithOpenedDate(openedDate)
                .WithClosedDate(closedDate)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal(openedDate, result.OpenedDate);
        Assert.Equal(closedDate, result.ClosedDate);
    }

    [Fact]
    public async Task Returns_Type()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithEstablishmentTypeName("Community school")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Type);
        Assert.Equal("Community school", result.Type.Value);
    }

    [Fact]
    public async Task Returns_Phase()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithEducationPhaseName("Primary")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Phase);
        Assert.Equal("Primary", result.Phase.Value);
    }

    [Fact]
    public async Task Returns_Group()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithGroupName("Trust A")
                .WithGroupUid(1234L)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Group);
        Assert.Equal("Trust A", result.Group.name);
        Assert.Equal("1234", result.Group.uid);
    }

    [Fact]
    public async Task Returns_GroupDetails()
    {
        // Arrange
        DateOnly groupOpenDate = new(2015, 4, 1);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithGroupTypeName("Multi-academy trust")
                .WithGroupOpenDate(groupOpenDate)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("Multi-academy trust", result.GroupType);
        Assert.Equal(groupOpenDate, result.GroupOpenDate);
    }

    [Fact]
    public async Task Returns_Address()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithSiteName("Main Site")
                .WithAddressLine1("1 Test Street")
                .WithAddressLine2("Test Area")
                .WithTown("Test Town")
                .WithCounty("Test County")
                .WithPostcode("TE1 1ST")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Address);
        Assert.Equal("Main Site", result.Address.Name);
        Assert.Equal("1 Test Street", result.Address.AddressLine1);
        Assert.Equal("Test Area", result.Address.AddressLine2);
        Assert.Equal("Test Town", result.Address.Town);
        Assert.Equal("Test County", result.Address.County);
        Assert.Equal("TE1 1ST", result.Address.Postcode);
    }

    [Fact]
    public async Task Returns_LocalAuthority()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithLocalAuthorityCode(801)
                .WithLocalAuthorityName("Test Local Authority")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.LocalAuthority);
        Assert.Equal("Test Local Authority", result.LocalAuthority.Name);

        Assert.Equal(
            801,
            result.LocalAuthority.Code);
    }

    [Fact]
    public async Task Returns_AgeRange()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithLowAge(5)
                .WithHighAge(11)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("5 to 11", result.AgeRange);
    }

    [Fact]
    public async Task Returns_Gender()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithGender("Mixed")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("Mixed", result.Gender);
    }

    [Fact]
    public async Task Returns_Pupils()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithNumberOfPupils(500)
                .WithNumberOfBoys(240)
                .WithNumberOfGirls(260)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Pupils);
        Assert.Equal(500, result.Pupils.Value.Total);
        Assert.Equal(240, result.Pupils.Value.Boys);
        Assert.Equal(260, result.Pupils.Value.Girls);
    }

    [Fact]
    public async Task Returns_FreeSchoolMeals()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithFsmNumber(75)
                .WithFsmPercentage(15.25m)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.FreeSchoolMeals);
        Assert.Equal(75, result.FreeSchoolMeals.Number);
        Assert.Equal(15.25m, result.FreeSchoolMeals.Percentage);
    }

    [Fact]
    public async Task Returns_ReligiousDetails()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithReligiousCharacter("Church of England")
                .WithReligiousEthos("Church of England")
                .WithDiocese("Diocese of Test")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("Church of England", result.ReligiousCharacter);
        Assert.Equal("Church of England", result.ReligiousEthos);
        Assert.Equal("Diocese of Test", result.Diocese);
    }

    [Fact]
    public async Task Returns_SenProvision()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithSenProvision("Special educational needs provision")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal(
            "Special educational needs provision",
            result.SenProvision);
    }

    [Fact]
    public async Task Returns_SenProvisions()
    {
        // Arrange
        List<string> senProvisions =
        [
            "Autistic spectrum disorder",
            "Speech, language and communication needs"
        ];

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithSen(senProvisions)
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal(senProvisions, result.SenProvisions);
    }

    [Fact]
    public async Task Returns_OfstedInspection()
    {
        // Arrange
        DateOnly inspectionDate = new(2025, 10, 15);

        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithOfstedInspectionDate(inspectionDate)
                .WithOfstedReportUrl("https://reports.ofsted.gov.uk/test-school")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.Ofsted);
        Assert.Equal(inspectionDate, result.Ofsted.InspectionDate);
        Assert.Equal(
            "https://reports.ofsted.gov.uk/test-school",
            result.Ofsted.ReportUrl);
    }

    [Fact]
    public async Task Returns_Headteacher()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithHeadteacherName("Dr Alex Smith")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.Equal("Dr Alex Smith", result.Headteacher);
    }

    [Fact]
    public async Task Returns_ContactDetails()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .WithWebsite("https://www.test-school.example")
                .WithTelephoneNumber("01234 567890")
                .Build();

        await SeedEstablishment(establishment);

        // Act
        EstablishmentDetailsModel result = await GetEstablishment();

        // Assert
        Assert.NotNull(result.ContactDetails);
        Assert.Equal(
            "https://www.test-school.example",
            result.ContactDetails.Website);
        Assert.Equal(
            "01234 567890",
            result.ContactDetails.TelephoneNumber);
    }

    [Fact]
    public async Task Returns_Governors()
    {
        // Arrange
        EstablishmentAggregate establishment =
            EstablishmentAggregateBuilder.Create()
                .WithUrn(Urn)
                .Build();

        EstablishmentGovernorAggregate firstGovernor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(123456L)
                .WithGovernorId("governor-123")
                .WithTitle("Mr")
                .WithFirstName("John")
                .WithLastName("Smith")
                .WithRole("Chair of Governors")
                .WithRoleOrder(1)
                .WithAppointingBody("Governing body")
                .WithAppointmentStartDate(new DateOnly(2024, 1, 1))
                .WithAppointmentEndDate(new DateOnly(2027, 1, 1))
                .Build();

        EstablishmentGovernorAggregate secondGovernor =
            EstablishmentGovernorAggregateBuilder.Create()
                .WithEstablishmentUrn(123456L)
                .WithGovernorId("governor-456")
                .WithTitle("Mrs")
                .WithFirstName("Jane")
                .WithLastName("Jones")
                .WithRole("Governor")
                .WithRoleOrder(2)
                .WithAppointingBody("Local authority")
                .WithAppointmentStartDate(new DateOnly(2025, 2, 1))
                .WithAppointmentEndDate(new DateOnly(2028, 2, 1))
                .Build();

        EstablishmentAggregateSeedData seed = new()
        {
            Establishment = establishment,
            Governors = [firstGovernor, secondGovernor]
        };

        await DatabaseFixture.SeedAsync<IEnumerable<EstablishmentAggregateSeedData>, EstablishmentAggregates>(
            [seed],
            TestContext.Current.CancellationToken);

        GetEstablishmentByUrnRequest request = new(Urn);

        // Act
        UseCaseResponse<EstablishmentDetailsReadModel> result =
            await ExecuteUseCase<
                GetEstablishmentByUrnRequest,
                EstablishmentDetailsReadModel>(
                request,
                TestContext.Current.CancellationToken);

        // Assert
        Assert.NotNull(result.Model.Establishment);
        Assert.Equal(2, result.Model.Establishment.Governors.Count());

        GovernorModel firstResult =
            Assert.Single(
                result.Model.Establishment.Governors,
                governor => governor.Identifier == new GovernanceIdentifier("governor-123"));

        Assert.Equal("Mr", firstResult.Title);
        Assert.Equal("John", firstResult.Firstname);
        Assert.Equal("Smith", firstResult.Lastname);
        Assert.Equal("Chair of Governors", firstResult.Role);
        Assert.Equal(1, firstResult.RoleOrder);
        Assert.Equal("Governing body", firstResult.AppointedBy);
        Assert.Equal(new DateOnly(2024, 1, 1), firstResult.StartDate);
        Assert.Equal(new DateOnly(2027, 1, 1), firstResult.EndDate);

        GovernorModel secondResult =
            Assert.Single(
                result.Model.Establishment.Governors,
                governor => governor.Identifier == new GovernanceIdentifier("governor-456"));

        Assert.Equal("Mrs", secondResult.Title);
        Assert.Equal("Jane", secondResult.Firstname);
        Assert.Equal("Jones", secondResult.Lastname);
        Assert.Equal("Governor", secondResult.Role);
        Assert.Equal(2, secondResult.RoleOrder);
        Assert.Equal("Local authority", secondResult.AppointedBy);
        Assert.Equal(new DateOnly(2025, 2, 1), secondResult.StartDate);
        Assert.Equal(new DateOnly(2028, 2, 1), secondResult.EndDate);
    }

    private async Task SeedEstablishment(
        EstablishmentAggregate establishment)
    {
        await DatabaseFixture.SeedAsync<IEnumerable<EstablishmentAggregateSeedData>, EstablishmentAggregates>(
            [new EstablishmentAggregateSeedData { Establishment = establishment }],
            TestContext.Current.CancellationToken);
    }

    private async Task<EstablishmentDetailsModel> GetEstablishment()
    {
        GetEstablishmentByUrnRequest request = new(Urn);

        UseCaseResponse<EstablishmentDetailsReadModel> result =
            await ExecuteUseCase<
                GetEstablishmentByUrnRequest,
                EstablishmentDetailsReadModel>(
                request,
                TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.NotNull(result.Model.Establishment);

        return result.Model.Establishment;
    }
}
