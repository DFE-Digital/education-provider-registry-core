using DfE.EducationProviderRegistry.Core.Query.Shared;

namespace DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;

public sealed record Governor
{
    public Governor(
        GovernanceIdentifier id,
        Name name,
        string role,
        int roleOrder,
        DateOnly startDate,
        DateOnly? endDate = null,
        string? title = null,
        string? appointedBy = null)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        Id = id;
        Name = name;
        Role = role;
        RoleOrder = roleOrder;
        StartDate = startDate;
        EndDate = endDate;
        Title = title;
        AppointedBy = appointedBy;
    }

    public GovernanceIdentifier Id { get; }

    public Name Name { get; }

    public string Role { get; }

    public int RoleOrder { get; }

    public string? Title { get; }

    public string? AppointedBy { get; }

    public DateOnly StartDate { get; }

    public DateOnly? EndDate { get; }
}
