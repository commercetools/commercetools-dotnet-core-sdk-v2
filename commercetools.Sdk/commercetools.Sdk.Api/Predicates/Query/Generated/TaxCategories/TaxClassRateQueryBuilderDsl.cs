// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class TaxClassRateQueryBuilderDsl
    {
        public TaxClassRateQueryBuilderDsl()
        {
        }

        public static TaxClassRateQueryBuilderDsl Of()
        {
            return new TaxClassRateQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<TaxClassRateQueryBuilderDsl>(p, TaxClassRateQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string> State()
        {
            return new ComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("state")),
            p => new CombinationQueryPredicate<TaxClassRateQueryBuilderDsl>(p, TaxClassRateQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string> ManagedRate()
        {
            return new ComparisonPredicateBuilder<TaxClassRateQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("managedRate")),
            p => new CombinationQueryPredicate<TaxClassRateQueryBuilderDsl>(p, TaxClassRateQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
