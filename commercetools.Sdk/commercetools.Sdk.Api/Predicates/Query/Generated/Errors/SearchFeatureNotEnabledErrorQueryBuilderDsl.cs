// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Errors
{

    public partial class SearchFeatureNotEnabledErrorQueryBuilderDsl
    {
        public SearchFeatureNotEnabledErrorQueryBuilderDsl()
        {
        }

        public static SearchFeatureNotEnabledErrorQueryBuilderDsl Of()
        {
            return new SearchFeatureNotEnabledErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<SearchFeatureNotEnabledErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<SearchFeatureNotEnabledErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<SearchFeatureNotEnabledErrorQueryBuilderDsl>(p, SearchFeatureNotEnabledErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<SearchFeatureNotEnabledErrorQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<SearchFeatureNotEnabledErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<SearchFeatureNotEnabledErrorQueryBuilderDsl>(p, SearchFeatureNotEnabledErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
