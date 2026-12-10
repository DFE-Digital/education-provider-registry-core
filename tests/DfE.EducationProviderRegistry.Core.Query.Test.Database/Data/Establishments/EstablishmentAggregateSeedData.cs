using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;

public sealed class EstablishmentAggregateSeedData
{
    public required EstablishmentAggregate Establishment { get; init; }

    public IReadOnlyCollection<EstablishmentGovernorAggregate> Governors { get; init; } = [];
}
