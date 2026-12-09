using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentProductsNotFoundWarningQueryBuilderDsl
    {
        public AgentProductsNotFoundWarningQueryBuilderDsl()
        {
        }

        public static AgentProductsNotFoundWarningQueryBuilderDsl Of()
        {
            return new AgentProductsNotFoundWarningQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentProductsNotFoundWarningQueryBuilderDsl>(p, AgentProductsNotFoundWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentProductsNotFoundWarningQueryBuilderDsl>(p, AgentProductsNotFoundWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<AgentProductsNotFoundWarningQueryBuilderDsl> UnresolvedProducts(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<AgentProductsNotFoundWarningQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("unresolvedProducts"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnresolvedProductQueryBuilderDsl.Of())),
                AgentProductsNotFoundWarningQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl> UnresolvedProducts()
        {
            return new CollectionPredicateBuilder<AgentProductsNotFoundWarningQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("unresolvedProducts")),
                    p => new CombinationQueryPredicate<AgentProductsNotFoundWarningQueryBuilderDsl>(p, AgentProductsNotFoundWarningQueryBuilderDsl.Of));
        }

    }
}
