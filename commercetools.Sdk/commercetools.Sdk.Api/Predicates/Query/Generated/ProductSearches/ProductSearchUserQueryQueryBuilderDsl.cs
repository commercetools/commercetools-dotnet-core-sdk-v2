// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.ProductSearches
{

    public partial class ProductSearchUserQueryQueryBuilderDsl
    {
        public ProductSearchUserQueryQueryBuilderDsl()
        {
        }

        public static ProductSearchUserQueryQueryBuilderDsl Of()
        {
            return new ProductSearchUserQueryQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string> Value()
        {
            return new ComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("value")),
            p => new CombinationQueryPredicate<ProductSearchUserQueryQueryBuilderDsl>(p, ProductSearchUserQueryQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string> Language()
        {
            return new ComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("language")),
            p => new CombinationQueryPredicate<ProductSearchUserQueryQueryBuilderDsl>(p, ProductSearchUserQueryQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string> Mode()
        {
            return new ComparisonPredicateBuilder<ProductSearchUserQueryQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("mode")),
            p => new CombinationQueryPredicate<ProductSearchUserQueryQueryBuilderDsl>(p, ProductSearchUserQueryQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
