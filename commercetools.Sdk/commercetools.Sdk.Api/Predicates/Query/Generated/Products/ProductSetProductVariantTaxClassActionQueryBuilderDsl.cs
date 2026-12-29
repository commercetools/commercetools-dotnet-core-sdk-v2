// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Products
{

    public partial class ProductSetProductVariantTaxClassActionQueryBuilderDsl
    {
        public ProductSetProductVariantTaxClassActionQueryBuilderDsl()
        {
        }

        public static ProductSetProductVariantTaxClassActionQueryBuilderDsl Of()
        {
            return new ProductSetProductVariantTaxClassActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<ProductSetProductVariantTaxClassActionQueryBuilderDsl>(p, ProductSetProductVariantTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, long> VariantId()
        {
            return new ComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, long>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("variantId")),
            p => new CombinationQueryPredicate<ProductSetProductVariantTaxClassActionQueryBuilderDsl>(p, ProductSetProductVariantTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string> Sku()
        {
            return new ComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("sku")),
            p => new CombinationQueryPredicate<ProductSetProductVariantTaxClassActionQueryBuilderDsl>(p, ProductSetProductVariantTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string> TaxClass()
        {
            return new ComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxClass")),
            p => new CombinationQueryPredicate<ProductSetProductVariantTaxClassActionQueryBuilderDsl>(p, ProductSetProductVariantTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, bool> Staged()
        {
            return new ComparisonPredicateBuilder<ProductSetProductVariantTaxClassActionQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("staged")),
            p => new CombinationQueryPredicate<ProductSetProductVariantTaxClassActionQueryBuilderDsl>(p, ProductSetProductVariantTaxClassActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
