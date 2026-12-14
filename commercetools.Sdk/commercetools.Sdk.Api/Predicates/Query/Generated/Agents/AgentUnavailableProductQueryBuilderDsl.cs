// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentUnavailableProductQueryBuilderDsl
    {
        public AgentUnavailableProductQueryBuilderDsl()
        {
        }

        public static AgentUnavailableProductQueryBuilderDsl Of()
        {
            return new AgentUnavailableProductQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentUnavailableProductQueryBuilderDsl, string> Sku()
        {
            return new ComparisonPredicateBuilder<AgentUnavailableProductQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("sku")),
            p => new CombinationQueryPredicate<AgentUnavailableProductQueryBuilderDsl>(p, AgentUnavailableProductQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<AgentUnavailableProductQueryBuilderDsl, string> Products()
        {
            return new ComparableCollectionPredicateBuilder<AgentUnavailableProductQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("products")),
            p => new CombinationQueryPredicate<AgentUnavailableProductQueryBuilderDsl>(p, AgentUnavailableProductQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
