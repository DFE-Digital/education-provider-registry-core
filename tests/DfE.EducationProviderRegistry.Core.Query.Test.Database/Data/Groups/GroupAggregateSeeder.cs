using DfE.EducationProviderRegistry.Data.DatabaseModels.Context;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;

namespace DfE.EducationProviderRegistry.Core.Query.Test.Database.Data.Groups;

internal sealed class GroupAggregateSeeder :
    ISeedDataHandler<IEnumerable<GroupAggregateSeedData>, GroupAggregates>
{
    public async Task<GroupAggregates> PersistAsync(
        IEnumerable<GroupAggregateSeedData> input,
        EducationProviderRegistryDbContext dbContext,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        List<GroupAggregateSeedData> seed = [.. input];

        if (seed.Count == 0)
        {
            return new GroupAggregates(values: []);
        }

        List<GroupAggregate> groups =
            [.. seed.Select(x => x.Group)];

        List<GroupGovernorAggregate> governors =
            [.. seed.SelectMany(x => x.Governors)];

        List<GroupEstablishmentAggregate> establishments =
            [.. seed.SelectMany(x => x.Establishments)];

        await dbContext.BulkInsertAsync(
            groups,
            bulkConfig: new()
            {
                SetOutputIdentity = true
            },
            cancellationToken: ct);

        if (governors.Count > 0)
        {
            await dbContext.BulkInsertAsync(
                governors,
                bulkConfig: new()
                {
                    SetOutputIdentity = true
                },
                cancellationToken: ct);
        }

        if (establishments.Count > 0)
        {
            await dbContext.BulkInsertAsync(
                establishments,
                bulkConfig: new()
                {
                    SetOutputIdentity = true
                },
                cancellationToken: ct);
        }

        long[] seededIds =
            [.. groups.Select(x => x.GroupAggregateId)];

        IQueryable<GroupAggregate> aggregate =
            dbContext.GroupAggregate.Where(group =>
                seededIds.Contains(group.GroupAggregateId));

        return new GroupAggregates(
            values: await aggregate.ToArrayAsync(cancellationToken: ct));
    }
}
