// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class McpServerSetCountryActionQueryBuilderDsl
    {
        public McpServerSetCountryActionQueryBuilderDsl()
        {
        }

        public static McpServerSetCountryActionQueryBuilderDsl Of()
        {
            return new McpServerSetCountryActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<McpServerSetCountryActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<McpServerSetCountryActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<McpServerSetCountryActionQueryBuilderDsl>(p, McpServerSetCountryActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<McpServerSetCountryActionQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<McpServerSetCountryActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<McpServerSetCountryActionQueryBuilderDsl>(p, McpServerSetCountryActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
