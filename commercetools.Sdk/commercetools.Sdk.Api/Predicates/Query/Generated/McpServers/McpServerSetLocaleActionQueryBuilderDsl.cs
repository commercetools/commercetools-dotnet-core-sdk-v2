// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class McpServerSetLocaleActionQueryBuilderDsl
    {
        public McpServerSetLocaleActionQueryBuilderDsl()
        {
        }

        public static McpServerSetLocaleActionQueryBuilderDsl Of()
        {
            return new McpServerSetLocaleActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<McpServerSetLocaleActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<McpServerSetLocaleActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<McpServerSetLocaleActionQueryBuilderDsl>(p, McpServerSetLocaleActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<McpServerSetLocaleActionQueryBuilderDsl, string> Locale()
        {
            return new ComparisonPredicateBuilder<McpServerSetLocaleActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("locale")),
            p => new CombinationQueryPredicate<McpServerSetLocaleActionQueryBuilderDsl>(p, McpServerSetLocaleActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
