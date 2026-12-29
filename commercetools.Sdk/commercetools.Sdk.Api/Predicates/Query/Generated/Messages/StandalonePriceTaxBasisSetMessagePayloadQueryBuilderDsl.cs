// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Messages
{

    public partial class StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl
    {
        public StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl()
        {
        }

        public static StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl Of()
        {
            return new StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl>(p, StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string> TaxBasis()
        {
            return new ComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxBasis")),
            p => new CombinationQueryPredicate<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl>(p, StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string> OldTaxBasis()
        {
            return new ComparisonPredicateBuilder<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("oldTaxBasis")),
            p => new CombinationQueryPredicate<StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl>(p, StandalonePriceTaxBasisSetMessagePayloadQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
