namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.DownloadService.DataTransferObjects;

public sealed record GroupDownloadDto
{
    public long GroupDownloadAggregateId { get; init; }
    public string? GroupId { get; init; }
    public long? GroupUid { get; init; }
    public string? GroupName { get; init; }
    public int? GroupTypeId { get; init; }
    public string? GroupType { get; init; }
    public int? GroupStatusId { get; init; }
    public string? GroupStatus { get; init; }
    public DateOnly? OpenDate { get; init; }
    public DateOnly? ClosedDate { get; init; }
    public DateOnly? IncorporatedOn { get; init; }
    public string? CompaniesHouseNumber { get; init; }
    public string? UkProviderReferenceNumber { get; init; }
    public string? HeadOfGroupTitle { get; init; }
    public string? HeadOfGroupFirstName { get; init; }
    public string? HeadOfGroupLastName { get; init; }
    public string? GroupAddressLine1 { get; init; }
    public string? GroupAddressLine2 { get; init; }
    public string? GroupAddressLine3 { get; init; }
    public string? GroupTownOrCity { get; init; }
    public string? GroupCounty { get; init; }
    public string? GroupPostcode { get; init; }
}
