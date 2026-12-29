using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl
    {
        public TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl Of()
        {
            return new TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl, string> Key()
        {
            return new ComparisonPredicateBuilder<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("key")),
            p => new CombinationQueryPredicate<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl> Rate(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rate"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl.Of())),
                TaxCategoryChangeManagedTaxRateActionQueryBuilderDsl.Of);
        }


    }
}
