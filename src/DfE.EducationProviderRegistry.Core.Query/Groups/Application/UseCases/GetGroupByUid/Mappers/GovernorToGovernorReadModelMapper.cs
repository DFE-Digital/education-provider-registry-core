using DfE.Core.Libraries.CrossCutting.Mapper;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.Model;
using DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Response;

namespace DfE.EducationProviderRegistry.Core.Query.Groups.Application.UseCases.GetGroupByUid.Mappers;

internal sealed class GovernorToGovernorReadModelMapper :
    IMapper<IEnumerable<Governor>, IReadOnlyCollection<GovernorReadModel>>
{
    public IReadOnlyCollection<GovernorReadModel> Map(
        IEnumerable<Governor> input)
    {
        return input?
            .OrderBy(governor => governor.RoleOrder)
            .Select(MapToReadModel)
            .ToArray() ?? [];
    }

    private static GovernorReadModel MapToReadModel(Governor governor) => new()
    {
        Identifier = governor.Id.Value,
        FullName = governor.Name.Value,
        Role = governor.Role,
        StartDate = governor.StartDate,
        EndDate = governor.EndDate,
        Title = governor.Title,
        AppointedBy = governor.AppointedBy
    };
}
