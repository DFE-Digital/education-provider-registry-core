using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Shared;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Groups.Persistence.Mappers;

internal sealed class GroupGovernorAggregateToGovernorsMapper :
    IMapper<IEnumerable<GroupGovernorAggregate>, IReadOnlyCollection<Governor>>
{
    public IReadOnlyCollection<Governor> Map(
        IEnumerable<GroupGovernorAggregate> input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input
            .OrderBy(governor => governor.RoleOrder)
            .Select(governor => new Governor(
                id: new GovernanceIdentifier(governor.GovernorId),
                name: GroupGovernorAggregateNameMapper.CreateName(governor),
                role: governor.Role,
                roleOrder: governor.RoleOrder,
                startDate: governor.AppointmentStartDate,
                endDate: governor.AppointmentEndDate,
                title: governor.Title,
                appointedBy: governor.AppointingBody))
            .ToArray();
    }
}
