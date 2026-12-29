using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;

namespace DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.GroupDetails;

public sealed class GovernorReadModelBuilder
{
    private string _identifier = "governor-1";
    private string _fullName = "Test Governor";
    private string _role = "Trustee";
    private DateOnly _startDate = new(2024, 1, 1);
    private DateOnly? _endDate;
    private string? _title = "Mr";
    private string? _appointedBy = "Appointed by academy members";

    public static GovernorReadModelBuilder Create() => new();

    public GovernorReadModelBuilder WithIdentifier(string identifier)
    {
        _identifier = identifier;
        return this;
    }

    public GovernorReadModelBuilder WithFullName(string fullName)
    {
        _fullName = fullName;
        return this;
    }

    public GovernorReadModelBuilder WithRole(string role)
    {
        _role = role;
        return this;
    }

    public GovernorReadModelBuilder WithStartDate(DateOnly startDate)
    {
        _startDate = startDate;
        return this;
    }

    public GovernorReadModelBuilder WithEndDate(DateOnly? endDate)
    {
        _endDate = endDate;
        return this;
    }

    public GovernorReadModelBuilder WithTitle(string? title)
    {
        _title = title;
        return this;
    }

    public GovernorReadModelBuilder WithAppointedBy(string? appointedBy)
    {
        _appointedBy = appointedBy;
        return this;
    }

    public GovernorReadModel Build() => new()
    {
        Identifier = _identifier,
        FullName = _fullName,
        Role = _role,
        StartDate = _startDate,
        EndDate = _endDate,
        Title = _title,
        AppointedBy = _appointedBy
    };
}
