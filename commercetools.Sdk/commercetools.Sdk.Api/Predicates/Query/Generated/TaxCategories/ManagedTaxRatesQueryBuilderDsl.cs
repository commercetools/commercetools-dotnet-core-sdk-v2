using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class ManagedTaxRatesQueryBuilderDsl
    {
        public ManagedTaxRatesQueryBuilderDsl()
        {
        }

        public static ManagedTaxRatesQueryBuilderDsl Of()
        {
            return new ManagedTaxRatesQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ManagedTaxRatesQueryBuilderDsl, string> Key()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRatesQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("key")),
            p => new CombinationQueryPredicate<ManagedTaxRatesQueryBuilderDsl>(p, ManagedTaxRatesQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ManagedTaxRatesQueryBuilderDsl> Rates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxRateQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxRateQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ManagedTaxRatesQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxRateQueryBuilderDsl.Of())),
                ManagedTaxRatesQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<ManagedTaxRatesQueryBuilderDsl> Rates()
        {
            return new CollectionPredicateBuilder<ManagedTaxRatesQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("rates")),
                    p => new CombinationQueryPredicate<ManagedTaxRatesQueryBuilderDsl>(p, ManagedTaxRatesQueryBuilderDsl.Of));
        }

    }
}
