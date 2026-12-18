using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryAddManagedTaxRateActionQueryBuilderDsl
    {
        public TaxCategoryAddManagedTaxRateActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryAddManagedTaxRateActionQueryBuilderDsl Of()
        {
            return new TaxCategoryAddManagedTaxRateActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryAddManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl, string> Key()
        {
            return new ComparisonPredicateBuilder<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("key")),
            p => new CombinationQueryPredicate<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryAddManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl> Rate(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<TaxCategoryAddManagedTaxRateActionQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rate"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.ManagedTaxRateDraftQueryBuilderDsl.Of())),
                TaxCategoryAddManagedTaxRateActionQueryBuilderDsl.Of);
        }


    }
}
