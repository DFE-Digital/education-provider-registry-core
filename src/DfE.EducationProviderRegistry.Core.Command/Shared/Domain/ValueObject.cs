namespace DfE.EducationProviderRegistry.Core.Command.Shared.Domain;

public abstract class ValueObject<TValueObject> where TValueObject : ValueObject<TValueObject>
{
    public override bool Equals(object? obj)
    {
        if (obj is not TValueObject other)
            return false;

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        int hash = 17;

        foreach (object component in GetEqualityComponents())
            hash = hash * 31 + (component?.GetHashCode() ?? 0);

        return hash;
    }

    protected abstract IEnumerable<object> GetEqualityComponents();


#pragma warning disable S3875 // "operator==" should not be overloaded on reference types Note: ValueObject semantics for equivalence between .Equals() and ==
    public static bool operator ==(ValueObject<TValueObject> left, ValueObject<TValueObject> right)
#pragma warning restore S3875 // "operator==" should not be overloaded on reference types
    {
        return Equals(left, right);
    }

    public static bool operator !=(ValueObject<TValueObject> left, ValueObject<TValueObject> right)
    {
        return !Equals(left, right);
    }
}
