using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentProductsNotAvailableErrorQueryBuilderDsl
    {
        public AgentProductsNotAvailableErrorQueryBuilderDsl()
        {
        }

        public static AgentProductsNotAvailableErrorQueryBuilderDsl Of()
        {
            return new AgentProductsNotAvailableErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentProductsNotAvailableErrorQueryBuilderDsl>(p, AgentProductsNotAvailableErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentProductsNotAvailableErrorQueryBuilderDsl>(p, AgentProductsNotAvailableErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<AgentProductsNotAvailableErrorQueryBuilderDsl> UnavailableProducts(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<AgentProductsNotAvailableErrorQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("unavailableProducts"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl.Of())),
                AgentProductsNotAvailableErrorQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl> UnavailableProducts()
        {
            return new CollectionPredicateBuilder<AgentProductsNotAvailableErrorQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("unavailableProducts")),
                    p => new CombinationQueryPredicate<AgentProductsNotAvailableErrorQueryBuilderDsl>(p, AgentProductsNotAvailableErrorQueryBuilderDsl.Of));
        }

    }
}
