using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.QueryEngine.DataTransferObjects;
using DfE.EducationProviderRegistry.Data.DatabaseModels.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Download.Shared.Infrastructure.QueryEngine.Extensions;

[ExcludeFromCodeCoverage]
public static class GroupDownloadAggregateExtensions
{
    public static Expression<Func<GroupDownloadAggregate, GroupDownloadDto>> ToDto => ga => new GroupDownloadDto
    {
        GroupDownloadAggregateId = ga.GroupDownloadAggregateId,
        GroupId = ga.GroupId,
        GroupUid = ga.GroupUid,
        GroupName = ga.GroupName,
        GroupTypeId = ga.GroupTypeId,
        GroupType = ga.GroupType,
        GroupStatusId = ga.GroupStatusId,
        GroupStatus = ga.GroupStatus,
        OpenDate = ga.OpenDate,
        ClosedDate = ga.ClosedDate,
        IncorporatedOn = ga.IncorporatedOn,
        CompaniesHouseNumber = ga.CompaniesHouseNumber,
        UkProviderReferenceNumber = ga.UkProviderReferenceNumber,
        HeadOfGroupTitle = ga.HeadOfGroupTitle,
        HeadOfGroupFirstName = ga.HeadOfGroupFirstName,
        HeadOfGroupLastName = ga.HeadOfGroupLastName,
        GroupAddressLine1 = ga.GroupAddressLine1,
        GroupAddressLine2 = ga.GroupAddressLine2,
        GroupAddressLine3 = ga.GroupAddressLine3,
        GroupTownOrCity = ga.GroupTownOrCity,
        GroupCounty = ga.GroupCounty,
        GroupPostcode = ga.GroupPostcode
    };
}
