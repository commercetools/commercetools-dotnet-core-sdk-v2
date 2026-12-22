// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class McpServerSetCurrencyCodeActionQueryBuilderDsl
    {
        public McpServerSetCurrencyCodeActionQueryBuilderDsl()
        {
        }

        public static McpServerSetCurrencyCodeActionQueryBuilderDsl Of()
        {
            return new McpServerSetCurrencyCodeActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<McpServerSetCurrencyCodeActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<McpServerSetCurrencyCodeActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<McpServerSetCurrencyCodeActionQueryBuilderDsl>(p, McpServerSetCurrencyCodeActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<McpServerSetCurrencyCodeActionQueryBuilderDsl, string> CurrencyCode()
        {
            return new ComparisonPredicateBuilder<McpServerSetCurrencyCodeActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("currencyCode")),
            p => new CombinationQueryPredicate<McpServerSetCurrencyCodeActionQueryBuilderDsl>(p, McpServerSetCurrencyCodeActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
