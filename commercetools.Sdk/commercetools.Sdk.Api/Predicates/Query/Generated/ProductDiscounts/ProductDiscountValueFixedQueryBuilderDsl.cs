using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.ProductDiscounts
{

    public partial class ProductDiscountValueFixedQueryBuilderDsl
    {
        public ProductDiscountValueFixedQueryBuilderDsl()
        {
        }

        public static ProductDiscountValueFixedQueryBuilderDsl Of()
        {
            return new ProductDiscountValueFixedQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProductDiscountValueFixedQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<ProductDiscountValueFixedQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<ProductDiscountValueFixedQueryBuilderDsl>(p, ProductDiscountValueFixedQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ProductDiscountValueFixedQueryBuilderDsl> Money(
            Func<commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ProductDiscountValueFixedQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("money"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyQueryBuilderDsl.Of())),
                ProductDiscountValueFixedQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<ProductDiscountValueFixedQueryBuilderDsl> Money()
        {
            return new CollectionPredicateBuilder<ProductDiscountValueFixedQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("money")),
                    p => new CombinationQueryPredicate<ProductDiscountValueFixedQueryBuilderDsl>(p, ProductDiscountValueFixedQueryBuilderDsl.Of));
        }

    }
}
