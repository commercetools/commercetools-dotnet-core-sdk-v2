using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryAddTaxClassActionQueryBuilderDsl
    {
        public TaxCategoryAddTaxClassActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryAddTaxClassActionQueryBuilderDsl Of()
        {
            return new TaxCategoryAddTaxClassActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryAddTaxClassActionQueryBuilderDsl>(p, TaxCategoryAddTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxCategoryAddTaxClassActionQueryBuilderDsl>(p, TaxCategoryAddTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<TaxCategoryAddTaxClassActionQueryBuilderDsl> Rates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<TaxCategoryAddTaxClassActionQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("rates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.TaxClassRateQueryBuilderDsl.Of())),
                TaxCategoryAddTaxClassActionQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl> Rates()
        {
            return new CollectionPredicateBuilder<TaxCategoryAddTaxClassActionQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("rates")),
                    p => new CombinationQueryPredicate<TaxCategoryAddTaxClassActionQueryBuilderDsl>(p, TaxCategoryAddTaxClassActionQueryBuilderDsl.Of));
        }

    }
}
