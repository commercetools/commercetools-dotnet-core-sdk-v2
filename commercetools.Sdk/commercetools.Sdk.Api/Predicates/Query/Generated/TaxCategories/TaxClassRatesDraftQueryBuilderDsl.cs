using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxClassRatesDraftQueryBuilderDsl
    {
        public TaxClassRatesDraftQueryBuilderDsl()
        {
        }

        public static TaxClassRatesDraftQueryBuilderDsl Of()
        {
            return new TaxClassRatesDraftQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxClassRatesDraftQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxClassRatesDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxClassRatesDraftQueryBuilderDsl>(p, TaxClassRatesDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<TaxClassRatesDraftQueryBuilderDsl> Rates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<TaxClassRatesDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl.Of())),
                TaxClassRatesDraftQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<TaxClassRatesDraftQueryBuilderDsl> Rates()
        {
            return new CollectionPredicateBuilder<TaxClassRatesDraftQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("rates")),
                    p => new CombinationQueryPredicate<TaxClassRatesDraftQueryBuilderDsl>(p, TaxClassRatesDraftQueryBuilderDsl.Of));
        }

    }
}
