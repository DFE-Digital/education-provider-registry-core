using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.DesignPatterns.Specification.Extensions;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Extensions;
using DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters.Models;

namespace DfE.EducationProviderRegistry.Core.Query.Search.Infrastructure.Filtering.Filters;

internal sealed class RangeCoverageFilter<TModel> : ISearchFilter<TModel>
{
    private readonly Expression<Func<TModel, int?>> _lowerBoundTarget;
    private readonly Expression<Func<TModel, int?>> _upperBoundTarget;

    public RangeCoverageFilter(
        Expression<Func<TModel, int?>> lowerPropertyTarget,
        Expression<Func<TModel, int?>> upperPropertyTarget)
    {
        ArgumentNullException.ThrowIfNull(lowerPropertyTarget);
        ArgumentNullException.ThrowIfNull(upperPropertyTarget);

        _lowerBoundTarget = lowerPropertyTarget;
        _upperBoundTarget = upperPropertyTarget;
    }

    public ISpecification<TModel> CreateSpecification(SearchFilterRequest request)
    {
        AgeRange filter =
            request.ParseNumericRange();

        BoundedRange<int> range =
            filter.Range;

        // Provider must contain the entire requested interval.
        if (range.HasLowerAndUpperBounds)
        {
            return _lowerBoundTarget.LessThanOrEqualTo(range.Lower!.Value)
                .And(_upperBoundTarget.GreaterThanOrEqualTo(range.Upper!.Value));
        }

        // Provider must contain the lower boundary.
        if (range.HasLowerBounds)
        {
            return _lowerBoundTarget.LessThanOrEqualTo(range.Lower.Value)
                .And(_upperBoundTarget.GreaterThanOrEqualTo(range.Lower!.Value));
        }

        // Provider must contain the upper boundary.
        return _lowerBoundTarget
            .LessThanOrEqualTo(range.Upper.Value)
            .And(_upperBoundTarget.GreaterThanOrEqualTo(range.Upper!.Value));
    }
}
