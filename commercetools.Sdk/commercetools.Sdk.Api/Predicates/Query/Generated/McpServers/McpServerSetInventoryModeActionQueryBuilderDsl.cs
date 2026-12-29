// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class McpServerSetInventoryModeActionQueryBuilderDsl
    {
        public McpServerSetInventoryModeActionQueryBuilderDsl()
        {
        }

        public static McpServerSetInventoryModeActionQueryBuilderDsl Of()
        {
            return new McpServerSetInventoryModeActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<McpServerSetInventoryModeActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<McpServerSetInventoryModeActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<McpServerSetInventoryModeActionQueryBuilderDsl>(p, McpServerSetInventoryModeActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<McpServerSetInventoryModeActionQueryBuilderDsl, string> InventoryMode()
        {
            return new ComparisonPredicateBuilder<McpServerSetInventoryModeActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("inventoryMode")),
            p => new CombinationQueryPredicate<McpServerSetInventoryModeActionQueryBuilderDsl>(p, McpServerSetInventoryModeActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
