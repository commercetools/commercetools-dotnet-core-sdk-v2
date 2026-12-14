// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Errors
{

    public partial class GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl
    {
        public GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl()
        {
        }

        public static GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl Of()
        {
            return new GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl>(p, GraphQLSearchFeatureNotEnabledErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
