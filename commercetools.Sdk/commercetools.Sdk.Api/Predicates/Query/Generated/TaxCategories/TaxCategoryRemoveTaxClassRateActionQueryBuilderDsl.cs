// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl
    {
        public TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl Of()
        {
            return new TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string> State()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("state")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
