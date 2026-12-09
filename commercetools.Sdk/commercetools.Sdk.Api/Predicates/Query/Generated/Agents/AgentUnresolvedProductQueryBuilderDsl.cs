// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentUnresolvedProductQueryBuilderDsl
    {
        public AgentUnresolvedProductQueryBuilderDsl()
        {
        }

        public static AgentUnresolvedProductQueryBuilderDsl Of()
        {
            return new AgentUnresolvedProductQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string> Product()
        {
            return new ComparisonPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("product")),
            p => new CombinationQueryPredicate<AgentUnresolvedProductQueryBuilderDsl>(p, AgentUnresolvedProductQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string> Identifiers()
        {
            return new ComparableCollectionPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("identifiers")),
            p => new CombinationQueryPredicate<AgentUnresolvedProductQueryBuilderDsl>(p, AgentUnresolvedProductQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string> Reason()
        {
            return new ComparisonPredicateBuilder<AgentUnresolvedProductQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("reason")),
            p => new CombinationQueryPredicate<AgentUnresolvedProductQueryBuilderDsl>(p, AgentUnresolvedProductQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
