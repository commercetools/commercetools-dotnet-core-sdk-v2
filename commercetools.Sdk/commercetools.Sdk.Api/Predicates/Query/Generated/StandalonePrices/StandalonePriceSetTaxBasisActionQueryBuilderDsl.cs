// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.StandalonePrices
{

    public partial class StandalonePriceSetTaxBasisActionQueryBuilderDsl
    {
        public StandalonePriceSetTaxBasisActionQueryBuilderDsl()
        {
        }

        public static StandalonePriceSetTaxBasisActionQueryBuilderDsl Of()
        {
            return new StandalonePriceSetTaxBasisActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<StandalonePriceSetTaxBasisActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<StandalonePriceSetTaxBasisActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<StandalonePriceSetTaxBasisActionQueryBuilderDsl>(p, StandalonePriceSetTaxBasisActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<StandalonePriceSetTaxBasisActionQueryBuilderDsl, string> TaxBasis()
        {
            return new ComparisonPredicateBuilder<StandalonePriceSetTaxBasisActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxBasis")),
            p => new CombinationQueryPredicate<StandalonePriceSetTaxBasisActionQueryBuilderDsl>(p, StandalonePriceSetTaxBasisActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
