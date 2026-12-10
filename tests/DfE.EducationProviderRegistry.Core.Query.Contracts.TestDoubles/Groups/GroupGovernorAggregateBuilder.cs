using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Groups;

public sealed class GroupGovernorAggregateBuilder
{
    private long _groupGovernorAggregateId;
    private long _groupUid;
    private string _governorId = "1234567";
    private string? _title = "Mr";
    private string? _firstName = "Test";
    private string _lastName = "Governor";
    private string _role = "Trustee";
    private int _roleOrder = 40;
    private string? _appointingBody = "Appointed by academy members";
    private DateOnly _appointmentStartDate = new(2024, 1, 1);
    private DateOnly? _appointmentEndDate;

    public static GroupGovernorAggregateBuilder Create() => new();
    public GroupGovernorAggregateBuilder WithGroupGovernorAggregateId(long value)
    {
        _groupGovernorAggregateId = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithGroupUid(long value)
    {
        _groupUid = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithGovernorId(string value)
    {
        _governorId = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithTitle(string? value)
    {
        _title = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithFirstName(string? value)
    {
        _firstName = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithLastName(string value)
    {
        _lastName = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithRole(string value)
    {
        _role = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithRoleOrder(int value)
    {
        _roleOrder = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithAppointingBody(string? value)
    {
        _appointingBody = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithAppointmentStartDate(DateOnly value)
    {
        _appointmentStartDate = value;
        return this;
    }

    public GroupGovernorAggregateBuilder WithAppointmentEndDate(DateOnly? value)
    {
        _appointmentEndDate = value;
        return this;
    }

    public GroupGovernorAggregate Build()
    {
        return new()
        {
            GroupGovernorAggregateId = _groupGovernorAggregateId,
            GroupUid = _groupUid,
            GovernorId = _governorId,
            Title = _title,
            FirstName = _firstName,
            LastName = _lastName,
            Role = _role,
            RoleOrder = _roleOrder,
            AppointingBody = _appointingBody,
            AppointmentStartDate = _appointmentStartDate,
            AppointmentEndDate = _appointmentEndDate
        };
    }
}
