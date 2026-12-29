// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Projects
{

    public partial class IdpClientSecretPostQueryBuilderDsl
    {
        public IdpClientSecretPostQueryBuilderDsl()
        {
        }

        public static IdpClientSecretPostQueryBuilderDsl Of()
        {
            return new IdpClientSecretPostQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string> TokenEndpointAuthMethod()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("tokenEndpointAuthMethod")),
            p => new CombinationQueryPredicate<IdpClientSecretPostQueryBuilderDsl>(p, IdpClientSecretPostQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string> ClientId()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("clientId")),
            p => new CombinationQueryPredicate<IdpClientSecretPostQueryBuilderDsl>(p, IdpClientSecretPostQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string> ClientSecret()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretPostQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("clientSecret")),
            p => new CombinationQueryPredicate<IdpClientSecretPostQueryBuilderDsl>(p, IdpClientSecretPostQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
