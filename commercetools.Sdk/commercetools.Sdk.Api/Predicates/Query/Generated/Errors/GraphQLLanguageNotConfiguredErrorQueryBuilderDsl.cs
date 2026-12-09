// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Errors
{

    public partial class GraphQLLanguageNotConfiguredErrorQueryBuilderDsl
    {
        public GraphQLLanguageNotConfiguredErrorQueryBuilderDsl()
        {
        }

        public static GraphQLLanguageNotConfiguredErrorQueryBuilderDsl Of()
        {
            return new GraphQLLanguageNotConfiguredErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<GraphQLLanguageNotConfiguredErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<GraphQLLanguageNotConfiguredErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<GraphQLLanguageNotConfiguredErrorQueryBuilderDsl>(p, GraphQLLanguageNotConfiguredErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
