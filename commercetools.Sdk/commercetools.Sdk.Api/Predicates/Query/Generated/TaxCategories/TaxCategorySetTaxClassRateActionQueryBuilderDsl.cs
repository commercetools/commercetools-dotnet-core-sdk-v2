// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategorySetTaxClassRateActionQueryBuilderDsl
    {
        public TaxCategorySetTaxClassRateActionQueryBuilderDsl()
        {
        }

        public static TaxCategorySetTaxClassRateActionQueryBuilderDsl Of()
        {
            return new TaxCategorySetTaxClassRateActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategorySetTaxClassRateActionQueryBuilderDsl>(p, TaxCategorySetTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxCategorySetTaxClassRateActionQueryBuilderDsl>(p, TaxCategorySetTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<TaxCategorySetTaxClassRateActionQueryBuilderDsl>(p, TaxCategorySetTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string> State()
        {
            return new ComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("state")),
            p => new CombinationQueryPredicate<TaxCategorySetTaxClassRateActionQueryBuilderDsl>(p, TaxCategorySetTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string> ManagedRate()
        {
            return new ComparisonPredicateBuilder<TaxCategorySetTaxClassRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("managedRate")),
            p => new CombinationQueryPredicate<TaxCategorySetTaxClassRateActionQueryBuilderDsl>(p, TaxCategorySetTaxClassRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
