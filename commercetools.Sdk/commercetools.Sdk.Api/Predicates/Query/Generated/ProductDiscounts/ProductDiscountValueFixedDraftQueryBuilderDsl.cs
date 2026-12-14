using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.ProductDiscounts
{

    public partial class ProductDiscountValueFixedDraftQueryBuilderDsl
    {
        public ProductDiscountValueFixedDraftQueryBuilderDsl()
        {
        }

        public static ProductDiscountValueFixedDraftQueryBuilderDsl Of()
        {
            return new ProductDiscountValueFixedDraftQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProductDiscountValueFixedDraftQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<ProductDiscountValueFixedDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<ProductDiscountValueFixedDraftQueryBuilderDsl>(p, ProductDiscountValueFixedDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ProductDiscountValueFixedDraftQueryBuilderDsl> Money(
            Func<commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyDraftQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyDraftQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ProductDiscountValueFixedDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("money"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Common.TypedMoneyDraftQueryBuilderDsl.Of())),
                ProductDiscountValueFixedDraftQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<ProductDiscountValueFixedDraftQueryBuilderDsl> Money()
        {
            return new CollectionPredicateBuilder<ProductDiscountValueFixedDraftQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("money")),
                    p => new CombinationQueryPredicate<ProductDiscountValueFixedDraftQueryBuilderDsl>(p, ProductDiscountValueFixedDraftQueryBuilderDsl.Of));
        }

    }
}
