// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Products
{

    public partial class ProductSetTaxClassActionQueryBuilderDsl
    {
        public ProductSetTaxClassActionQueryBuilderDsl()
        {
        }

        public static ProductSetTaxClassActionQueryBuilderDsl Of()
        {
            return new ProductSetTaxClassActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProductSetTaxClassActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<ProductSetTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<ProductSetTaxClassActionQueryBuilderDsl>(p, ProductSetTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSetTaxClassActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<ProductSetTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<ProductSetTaxClassActionQueryBuilderDsl>(p, ProductSetTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
