using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;

namespace DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.GroupDetails;

public static class GovernorReadModelTestDoubles
{
    private const string GovernorNamePrefix = "Test Governor";

    public static GovernorReadModel CreateWith(
        string identifier = "governor-1",
        string fullName = "Test Governor",
        string role = "Trustee",
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? title = "Mr",
        string? appointedBy = "Appointed by academy members")
    {
        return new GovernorReadModel
        {
            Identifier = identifier,
            FullName = fullName,
            Role = role,
            StartDate = startDate ?? new DateOnly(2024, 1, 1),
            EndDate = endDate,
            Title = title,
            AppointedBy = appointedBy
        };
    }

    public static IReadOnlyCollection<GovernorReadModel> CreateWith(
        params (string Identifier, string FullName)[] inputs)
    {
        List<GovernorReadModel> governors = new(inputs.Length);

        foreach ((string identifier, string fullName) in inputs)
        {
            governors.Add(
                CreateWith(
                    identifier: identifier,
                    fullName: fullName));
        }

        return governors.AsReadOnly();
    }

    public static IReadOnlyCollection<GovernorReadModel> Create(int count = 1)
    {
        List<GovernorReadModel> governors = new(count);

        for (int i = 0; i < count; i++)
        {
            governors.Add(
                CreateWith(
                    identifier: $"governor-{i}",
                    fullName: $"{GovernorNamePrefix} {i}"));
        }

        return governors.AsReadOnly();
    }
}
