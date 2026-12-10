namespace DfE.EducationProviderRegistry.Core.Query.Download.Datasets.Infrastructure.DataTransferObjects;

public sealed class EstablishmentDownloadDto
{
    public long EstablishmentDownloadAggregateId { get; set; }
    public long? Urn { get; set; }
    public string? EstablishmentNumber { get; set; }
    public string? ProviderName { get; set; }
    public int? LocalAuthorityId { get; set; }
    public string? LocalAuthority { get; set; }
    public int? ProviderStatusId { get; set; }
    public string? ProviderStatus { get; set; }
    public long? UniqueReferenceNumber { get; set; }
    public long? UkProviderReferenceNumber { get; set; }
    public int? NumberOfPupilsStudents { get; set; }
    public string? TownOrCity { get; set; }
    public string? County { get; set; }
    public string? Postcode { get; set; }
    public string? ProviderType { get; set; }
    public string? EducationPhase { get; set; }
    public string? CompaniesHouseNumber { get; set; }
}
