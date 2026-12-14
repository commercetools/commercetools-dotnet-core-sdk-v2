// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Errors
{

    public partial class LanguageNotConfiguredErrorQueryBuilderDsl
    {
        public LanguageNotConfiguredErrorQueryBuilderDsl()
        {
        }

        public static LanguageNotConfiguredErrorQueryBuilderDsl Of()
        {
            return new LanguageNotConfiguredErrorQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<LanguageNotConfiguredErrorQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<LanguageNotConfiguredErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<LanguageNotConfiguredErrorQueryBuilderDsl>(p, LanguageNotConfiguredErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<LanguageNotConfiguredErrorQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<LanguageNotConfiguredErrorQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<LanguageNotConfiguredErrorQueryBuilderDsl>(p, LanguageNotConfiguredErrorQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
