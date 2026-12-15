using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.TaxCategories
{

    public partial class ManagedTaxRateDraftQueryBuilderDsl
    {
        public ManagedTaxRateDraftQueryBuilderDsl()
        {
        }

        public static ManagedTaxRateDraftQueryBuilderDsl Of()
        {
            return new ManagedTaxRateDraftQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string> Name()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("name")),
            p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, decimal> Amount()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, decimal>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("amount")),
            p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string> State()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("state")),
            p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl> SubRates(
            Func<commercetools.Sdk.Api.Predicates.Query.TaxCategories.SubRateQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.TaxCategories.SubRateQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("subRates"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.TaxCategories.SubRateQueryBuilderDsl.Of())),
                ManagedTaxRateDraftQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl> SubRates()
        {
            return new CollectionPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("subRates")),
                    p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of));
        }
        public IComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string> TaxRoundingTarget()
        {
            return new ComparisonPredicateBuilder<ManagedTaxRateDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("taxRoundingTarget")),
            p => new CombinationQueryPredicate<ManagedTaxRateDraftQueryBuilderDsl>(p, ManagedTaxRateDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
