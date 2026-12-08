namespace DfE.EducationProviderRegistry.Core.Command.Shared.Domain;

public abstract class AggregateRoot<TIdentifier> : Entity<TIdentifier>, IRaiseDomainEvents
    where TIdentifier : ValueObject<TIdentifier>
{
    private readonly List<IDomainEvent> _domainEvents;

    protected AggregateRoot(TIdentifier identifier)
        : base(identifier) =>
        _domainEvents = [];

    public void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    public IEnumerable<IDomainEvent> GetUncommittedDomainEvents() =>
        _domainEvents.AsEnumerable();

    public void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents() =>
        _domainEvents?.Clear();
}
