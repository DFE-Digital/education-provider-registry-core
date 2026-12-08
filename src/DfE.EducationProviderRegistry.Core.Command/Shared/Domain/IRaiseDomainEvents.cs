namespace DfE.EducationProviderRegistry.Core.Command.Shared.Domain;

/// <summary>
/// Defines the contract for domain objects capable of raising and managing domain events.
/// </summary>
/// <remarks>
/// This interface is typically implemented by aggregate roots to record domain events
/// as part of state‑changing operations.  
///  
/// Events raised through this interface are collected until they are dispatched by an
/// application‑level event publisher, enabling clean separation between domain logic
/// and side‑effects.
/// </remarks>
public interface IRaiseDomainEvents
{
    /// <summary>
    /// Records a domain event to be published later.
    /// </summary>
    /// <param name="domainEvent">The domain event to raise.</param>
    void RaiseDomainEvent(IDomainEvent domainEvent);

    /// <summary>
    /// Retrieves all domain events that have been raised but not yet committed or published.
    /// </summary>
    /// <returns>A sequence of uncommitted <see cref="IDomainEvent"/> instances.</returns>
    IEnumerable<IDomainEvent> GetUncommittedDomainEvents();

    /// <summary>
    /// Removes a previously raised domain event.
    /// </summary>
    /// <param name="domainEvent">The domain event to remove.</param>
    void RemoveDomainEvent(IDomainEvent domainEvent);

    /// <summary>
    /// Clears all uncommitted domain events.
    /// </summary>
    void ClearDomainEvents();
}
