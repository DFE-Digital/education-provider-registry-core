using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.DesignPatterns.Specification.Extensions;

namespace DfE.EducationProviderRegistry.Core.Query.Shared.Specifications.Helpers;

public static class SpecificationCombiner
{
    public static ISpecification<TEntity> CombineSpecifications<TEntity>(
        this ISpecification<TEntity>? searchSpecification,
        Expression<Func<TEntity, bool>>? filterPredicate)
    {
        ISpecification<TEntity>? combined = searchSpecification;

        if (filterPredicate is not null)
        {
            PredicateSpecification<TEntity> filterSpec = new(filterPredicate);

            combined =
                combined is null ?
                filterSpec : combined.And(filterSpec);
        }

        return combined ??
            new PredicateSpecification<TEntity>(static _ => true);
    }

    internal sealed class PredicateSpecification<
        TEntity>(Expression<Func<TEntity, bool>> predicate) : ISpecification<TEntity>
    {
        private readonly Expression<Func<TEntity, bool>> _predicate =
            predicate ?? throw new ArgumentNullException(nameof(predicate));

        private readonly Lazy<Func<TEntity, bool>> _compiledPredicate =
            new(predicate.Compile);

        public Expression<Func<TEntity, bool>> ToExpression() => _predicate;

        public bool IsSatisfiedBy(TEntity candidate) => _compiledPredicate.Value(candidate);
    }
}
