using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;

public sealed class GroupAggregateSeedData
{
    public required GroupAggregate Group { get; init; }
    public IReadOnlyCollection<GroupGovernorAggregate> Governors { get; init; } = [];
    public IReadOnlyCollection<GroupEstablishmentAggregate> Establishments { get; init; } = [];
}
