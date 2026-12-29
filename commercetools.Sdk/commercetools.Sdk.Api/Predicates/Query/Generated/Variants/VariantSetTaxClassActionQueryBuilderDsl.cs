// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Variants
{

    public partial class VariantSetTaxClassActionQueryBuilderDsl
    {
        public VariantSetTaxClassActionQueryBuilderDsl()
        {
        }

        public static VariantSetTaxClassActionQueryBuilderDsl Of()
        {
            return new VariantSetTaxClassActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<VariantSetTaxClassActionQueryBuilderDsl>(p, VariantSetTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<VariantSetTaxClassActionQueryBuilderDsl>(p, VariantSetTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, bool> Staged()
        {
            return new ComparisonPredicateBuilder<VariantSetTaxClassActionQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("staged")),
            p => new CombinationQueryPredicate<VariantSetTaxClassActionQueryBuilderDsl>(p, VariantSetTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
