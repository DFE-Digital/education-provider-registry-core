namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Infrastructure.DataTransferObjects;

public sealed class SearchAggregateDto
{
    public long SearchAggregateId { get; set; }
    public int? AcademyCounts { get; set; }
    public string? CompaniesHouseNumber { get; set; }
    public string? County { get; set; }
    public string? DfeNumber { get; set; }
    public string? EstablishmentStatus { get; set; }
    public string? GroupId { get; set; }
    public string? GroupName { get; set; }
    public string? GroupStatus { get; set; }
    public string? GroupUid { get; set; }
    public int? LaEstab { get; set; }
    public string? LocalAuthorityName { get; set; }
    public string? Postcode { get; set; }
    public string? ProviderAddress { get; set; }
    public string? ProviderCategory { get; set; }
    public long? ProviderId { get; set; }
    public string? ProviderName { get; set; }
    public int? ProviderTypeId { get; set; }
    public string? ProviderTypeName { get; set; }
    public string? Town { get; set; }
    public string? UkProviderReferenceNumber { get; set; }
}
