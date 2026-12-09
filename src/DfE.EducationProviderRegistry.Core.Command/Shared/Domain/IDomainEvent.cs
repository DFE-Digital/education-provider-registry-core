namespace DfE.EducationProviderRegistry.Core.Command.Shared.Domain;

public interface IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier for this domain event instance.
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// Gets the UTC timestamp indicating when the event occurred.
    /// </summary>
    DateTime Created { get; }
}
