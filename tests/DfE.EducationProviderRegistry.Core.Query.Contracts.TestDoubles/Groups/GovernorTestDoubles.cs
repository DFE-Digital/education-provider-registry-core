using Bogus;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Shared;

namespace DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;

public static class GovernorTestDoubles
{
    public static IReadOnlyCollection<Governor> Create(int count = 1)
    {
        Faker faker = new();

        List<Governor> governors = new(count);

        for (int i = 0; i < count; i++)
        {
            governors.Add(
                CreateWith(
                    id: faker.Random.Number(1000000, 7777777).ToString(),
                    name: faker.Person.FullName,
                    role: "Trustee",
                    roleOrder: 40,
                    startDate: DateOnly.FromDateTime(faker.Date.Past()),
                    endDate: DateOnly.FromDateTime(faker.Date.Future()),
                    title: faker.Name.Prefix(),
                    appointedBy: faker.PickRandom(
                        "Appointed by academy members",
                        "Appointed by foundation/Trust",
                        "Appointed by GB/board")));
        }

        return governors.AsReadOnly();
    }

    public static Governor CreateWith(
        string id = "1234567",
        string name = "Test Governor",
        string role = "Trustee",
        int roleOrder = 40,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? title = "Mr",
        string? appointedBy = "Appointed by academy members")
    {
        return new(
            new GovernanceIdentifier(id),
            new Name(name),
            role,
            roleOrder,
            startDate ?? new DateOnly(2024, 1, 1),
            endDate,
            title,
            appointedBy);
    }

    public static IReadOnlyCollection<Governor> CreateWith(
        params (string Id, string Name, string Role, int RoleOrder, DateOnly StartDate)[] inputs)
    {
        List<Governor> governors = new(inputs.Length);

        foreach ((
            string id,
            string name,
            string role,
            int roleOrder,
            DateOnly startDate) in inputs)
        {
            governors.Add(
                CreateWith(
                    id: id,
                    name: name,
                    role: role,
                    roleOrder: roleOrder,
                    startDate: startDate));
        }

        return governors.AsReadOnly();
    }
}
