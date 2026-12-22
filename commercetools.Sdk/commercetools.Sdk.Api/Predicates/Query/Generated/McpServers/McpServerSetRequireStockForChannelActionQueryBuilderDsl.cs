// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class McpServerSetRequireStockForChannelActionQueryBuilderDsl
    {
        public McpServerSetRequireStockForChannelActionQueryBuilderDsl()
        {
        }

        public static McpServerSetRequireStockForChannelActionQueryBuilderDsl Of()
        {
            return new McpServerSetRequireStockForChannelActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<McpServerSetRequireStockForChannelActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<McpServerSetRequireStockForChannelActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<McpServerSetRequireStockForChannelActionQueryBuilderDsl>(p, McpServerSetRequireStockForChannelActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<McpServerSetRequireStockForChannelActionQueryBuilderDsl, bool> RequireStockForChannel()
        {
            return new ComparisonPredicateBuilder<McpServerSetRequireStockForChannelActionQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("requireStockForChannel")),
            p => new CombinationQueryPredicate<McpServerSetRequireStockForChannelActionQueryBuilderDsl>(p, McpServerSetRequireStockForChannelActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
