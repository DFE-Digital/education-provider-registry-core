namespace DfE.EducationProviderRegistry.Core.Command.Shared.Domain;

public abstract class Entity<TIdentifier> where TIdentifier : ValueObject<TIdentifier>
{
    public virtual TIdentifier Identifier { get; init; }

    protected virtual object EntityInstance => this;

    protected Entity(TIdentifier identifier)
    {
        Identifier = identifier ?? throw new ArgumentNullException(nameof(identifier));
    }

    public override bool Equals(object? obj)
    {

        if (obj is not Entity<TIdentifier> comparableEntity)
        {
            return false;
        }
        if (ReferenceEquals(this, comparableEntity))
        {
            return true;
        }

        if (EntityInstance.GetType() != comparableEntity.GetType())
        {
            return false;
        }

        return Identifier.Equals(comparableEntity.Identifier);
    }

    public override int GetHashCode() => HashCode.Combine(EntityInstance.GetType(), Identifier);
}
