namespace DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;

public sealed record GroupReadModel
{
    public required string Name { get; init; }
    public required long GroupUID { get; init; }
    public required string? GroupId { get; init; }
    public required IReadOnlyCollection<GovernorReadModel> Governors { get; init; }
    public required IReadOnlyCollection<EstablishmentReadModel> Establishments { get; init; }
    public string? UKPRN { get; init; }
    public string? CompaniesHouseId { get; init; }
    public string? Address { get; init; }
    public string? Status { get; init; }
    public required string TypeCode { get; init; }
    public string? TypeName { get; init; }


    public string? StatusLabel { get; init; }
    public DateOnly? OpenedDate { get; init; }
    public DateOnly? ClosedDate { get; init; }
}

public sealed record GroupReadModelResponse
{
    public required GroupReadModel? Group { get; init; }
}
