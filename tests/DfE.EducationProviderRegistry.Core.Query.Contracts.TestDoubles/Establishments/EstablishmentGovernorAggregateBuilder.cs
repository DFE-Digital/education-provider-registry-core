using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Contracts.TestDoubles.Establishments;

public sealed class EstablishmentGovernorAggregateBuilder
{
    private long _establishmentUrn = 123456;
    private string _governorId = "GOV001";
    private string? _title = "Mr";
    private string? _firstName = "Joe";
    private string _lastName = "Bloggs";
    private string _role = "Member";
    private int _roleOrder = 50;
    private string? _appointingBody = "Test Appointing Body";
    private DateOnly _appointmentStartDate = new(2023, 1, 1);
    private DateOnly? _appointmentEndDate;

    private EstablishmentGovernorAggregateBuilder()
    {
    }

    public static EstablishmentGovernorAggregateBuilder Create() => new();

    public EstablishmentGovernorAggregateBuilder WithEstablishmentUrn(long establishmentUrn)
    {
        _establishmentUrn = establishmentUrn;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithGovernorId(string governorId)
    {
        _governorId = governorId;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithTitle(string? title)
    {
        _title = title;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithFirstName(string? firstName)
    {
        _firstName = firstName;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithRole(string role)
    {
        _role = role;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithRoleOrder(int roleOrder)
    {
        _roleOrder = roleOrder;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithAppointingBody(string? appointingBody)
    {
        _appointingBody = appointingBody;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithAppointmentStartDate(DateOnly appointmentStartDate)
    {
        _appointmentStartDate = appointmentStartDate;
        return this;
    }

    public EstablishmentGovernorAggregateBuilder WithAppointmentEndDate(DateOnly? appointmentEndDate)
    {
        _appointmentEndDate = appointmentEndDate;
        return this;
    }

    public EstablishmentGovernorAggregate Build()
    {
        return new EstablishmentGovernorAggregate
        {
            EstablishmentUrn = _establishmentUrn,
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
