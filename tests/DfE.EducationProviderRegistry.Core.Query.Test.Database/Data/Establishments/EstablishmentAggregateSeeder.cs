using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Establishments;

public sealed class EstablishmentAggregateSeedData
{
    public required EstablishmentAggregate Establishment { get; init; }

    public IReadOnlyCollection<EstablishmentGovernorAggregate> Governors { get; init; } = [];
}

internal sealed class EstablishmentAggregateSeeder :
    ISeedDataHandler<
        IEnumerable<EstablishmentAggregateSeedData>,
            EstablishmentAggregates>
{
    public async Task<EstablishmentAggregates> PersistAsync(
        IEnumerable<EstablishmentAggregateSeedData> input,
        EducationProviderRegistryDbContext dbContext,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        List<EstablishmentAggregateSeedData> seed = [.. input];

        if (seed.Count == 0)
        {
            return new EstablishmentAggregates(values: []);
        }

        List<EstablishmentAggregate> establishments =
            [.. seed.Select(x => x.Establishment)];

        List<EstablishmentGovernorAggregate> governors =
            [.. seed.SelectMany(x => x.Governors)];

        await dbContext.BulkInsertAsync(
            establishments,
            bulkConfig: new BulkConfig { SetOutputIdentity = true },
            cancellationToken: ct);

        if (governors.Count > 0)
        {
            await dbContext.BulkInsertAsync(
                governors,
                bulkConfig: new BulkConfig { SetOutputIdentity = true },
                cancellationToken: ct);
        }

        long[] seededIds =
            [.. establishments.Select(x => x.EstablishmentAggregateId)];

        IQueryable<EstablishmentAggregate> aggregate =
            dbContext.EstablishmentAggregate.Where(establishment =>
                seededIds.Contains(establishment.EstablishmentAggregateId));

        return new EstablishmentAggregates(
            values: await aggregate.ToArrayAsync(cancellationToken: ct));
    }
}
