using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentProductsNotAvailableWarningQueryBuilderDsl
    {
        public AgentProductsNotAvailableWarningQueryBuilderDsl()
        {
        }

        public static AgentProductsNotAvailableWarningQueryBuilderDsl Of()
        {
            return new AgentProductsNotAvailableWarningQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentProductsNotAvailableWarningQueryBuilderDsl>(p, AgentProductsNotAvailableWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentProductsNotAvailableWarningQueryBuilderDsl>(p, AgentProductsNotAvailableWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<AgentProductsNotAvailableWarningQueryBuilderDsl> UnavailableProducts(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<AgentProductsNotAvailableWarningQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("unavailableProducts"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentUnavailableProductQueryBuilderDsl.Of())),
                AgentProductsNotAvailableWarningQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl> UnavailableProducts()
        {
            return new CollectionPredicateBuilder<AgentProductsNotAvailableWarningQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("unavailableProducts")),
                    p => new CombinationQueryPredicate<AgentProductsNotAvailableWarningQueryBuilderDsl>(p, AgentProductsNotAvailableWarningQueryBuilderDsl.Of));
        }

    }
}
