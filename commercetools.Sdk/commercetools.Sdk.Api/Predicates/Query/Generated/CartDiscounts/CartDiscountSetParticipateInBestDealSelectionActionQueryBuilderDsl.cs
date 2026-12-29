// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.CartDiscounts
{

    public partial class CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl
    {
        public CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl()
        {
        }

        public static CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl Of()
        {
            return new CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl>(p, CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl, bool> ParticipateInBestDealSelection()
        {
            return new ComparisonPredicateBuilder<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("participateInBestDealSelection")),
            p => new CombinationQueryPredicate<CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl>(p, CartDiscountSetParticipateInBestDealSelectionActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
