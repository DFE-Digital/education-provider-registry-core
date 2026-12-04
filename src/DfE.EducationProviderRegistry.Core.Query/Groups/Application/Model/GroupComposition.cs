namespace DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;

public sealed record GroupComposition
{
    public GroupComposition(
        IEnumerable<Governor>? governors = null,
        IEnumerable<Establishment>? establishments = null)
    {
        Governors = governors?.ToList() ?? [];
        Establishments = establishments?.ToList() ?? [];
    }

    public IReadOnlyCollection<Governor> Governors { get; }
    public IReadOnlyCollection<Establishment> Establishments { get; }

    public bool Equals(GroupComposition? other)
    {
        if (other is null)
        {
            return false;
        }

        return Governors.SequenceEqual(other.Governors)
            && Establishments.SequenceEqual(other.Establishments);
    }

    public override int GetHashCode()
    {
        HashCode hash = new();

        foreach (Governor governor in Governors)
        {
            hash.Add(governor);
        }

        foreach (Establishment establishment in Establishments)
        {
            hash.Add(establishment);
        }

        return hash.ToHashCode();
    }
}
