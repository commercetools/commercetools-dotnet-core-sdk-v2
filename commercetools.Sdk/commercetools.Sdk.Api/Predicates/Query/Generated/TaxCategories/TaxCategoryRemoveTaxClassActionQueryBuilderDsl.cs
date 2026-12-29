// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxCategoryRemoveTaxClassActionQueryBuilderDsl
    {
        public TaxCategoryRemoveTaxClassActionQueryBuilderDsl()
        {
        }

        public static TaxCategoryRemoveTaxClassActionQueryBuilderDsl Of()
        {
            return new TaxCategoryRemoveTaxClassActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxCategoryRemoveTaxClassActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<TaxCategoryRemoveTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<TaxCategoryRemoveTaxClassActionQueryBuilderDsl>(p, TaxCategoryRemoveTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
