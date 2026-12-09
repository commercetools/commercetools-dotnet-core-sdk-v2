using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentProductsNotFoundErrorQueryBuilderDsl
    {
        public AgentProductsNotFoundErrorQueryBuilderDsl()
        {
        }

        public static AgentProductsNotFoundErrorQueryBuilderDsl Of()
        {
            return new AgentProductsNotFoundErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentProductsNotFoundErrorQueryBuilderDsl>(p, AgentProductsNotFoundErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentProductsNotFoundErrorQueryBuilderDsl>(p, AgentProductsNotFoundErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<AgentProductsNotFoundErrorQueryBuilderDsl> UnresolvedProducts(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<AgentProductsNotFoundErrorQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("unresolvedProducts"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl.Of())),
                AgentProductsNotFoundErrorQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl> UnresolvedProducts()
        {
            return new CollectionPredicateBuilder<AgentProductsNotFoundErrorQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("unresolvedProducts")),
                    p => new CombinationQueryPredicate<AgentProductsNotFoundErrorQueryBuilderDsl>(p, AgentProductsNotFoundErrorQueryBuilderDsl.Of));
        }

    }
}
