// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl
    {
        public TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl Of()
        {
            return new TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string> Key()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("key")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string> State()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("state")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl>(p, TaxCategoryRemoveManagedTaxRateActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
