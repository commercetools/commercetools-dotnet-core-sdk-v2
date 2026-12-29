using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class ManagedTaxRatesDraftQueryBuilderDsl
    {
        public ManagedTaxRatesDraftQueryBuilderDsl()
        {
        }

        public static ManagedTaxRatesDraftQueryBuilderDsl Of()
        {
            return new ManagedTaxRatesDraftQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ManagedTaxRatesDraftQueryBuilderDsl, string> Key()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRatesDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("key")),
            p => new CombinationQueryPredicate<ManagedTaxRatesDraftQueryBuilderDsl>(p, ManagedTaxRatesDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ManagedTaxRatesDraftQueryBuilderDsl> Rates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ManagedTaxRatesDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl.Of())),
                ManagedTaxRatesDraftQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<ManagedTaxRatesDraftQueryBuilderDsl> Rates()
        {
            return new CollectionPredicateBuilder<ManagedTaxRatesDraftQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("rates")),
                    p => new CombinationQueryPredicate<ManagedTaxRatesDraftQueryBuilderDsl>(p, ManagedTaxRatesDraftQueryBuilderDsl.Of));
        }

    }
}
