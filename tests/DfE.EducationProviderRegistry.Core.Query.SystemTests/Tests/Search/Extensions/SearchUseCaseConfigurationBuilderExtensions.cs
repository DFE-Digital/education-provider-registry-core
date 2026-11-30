namespace DfE.EducationProviderRegistry.Core.Query.SystemTests.Tests.Search.Extensions;

internal static class SearchUseCaseConfigurationBuilderExtensions
{
    public static SearchUseCaseConfigurationBuilder AddDefaultSearchTermBehaviour(this SearchUseCaseConfigurationBuilder builder, string term)
    {
        return builder.WithSearchTerm(
                term,
                (field) =>
                    field
                        .WithFieldName(nameof(SearchAggregate.ProviderName))
                        .AppendContainsMatchBehaviour());
    }
}
