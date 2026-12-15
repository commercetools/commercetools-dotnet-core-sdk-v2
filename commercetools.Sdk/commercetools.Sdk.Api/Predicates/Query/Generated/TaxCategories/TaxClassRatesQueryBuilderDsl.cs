using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxClassRatesQueryBuilderDsl
    {
        public TaxClassRatesQueryBuilderDsl()
        {
        }

        public static TaxClassRatesQueryBuilderDsl Of()
        {
            return new TaxClassRatesQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxClassRatesQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxClassRatesQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxClassRatesQueryBuilderDsl>(p, TaxClassRatesQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<TaxClassRatesQueryBuilderDsl> Rates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<TaxClassRatesQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl.Of())),
                TaxClassRatesQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<TaxClassRatesQueryBuilderDsl> Rates()
        {
            return new CollectionPredicateBuilder<TaxClassRatesQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("rates")),
                    p => new CombinationQueryPredicate<TaxClassRatesQueryBuilderDsl>(p, TaxClassRatesQueryBuilderDsl.Of));
        }

    }
}
