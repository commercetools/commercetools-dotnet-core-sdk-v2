// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Projects
{

    public partial class IdpClientSecretBasicQueryBuilderDsl
    {
        public IdpClientSecretBasicQueryBuilderDsl()
        {
        }

        public static IdpClientSecretBasicQueryBuilderDsl Of()
        {
            return new IdpClientSecretBasicQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string> TokenEndpointAuthMethod()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("tokenEndpointAuthMethod")),
            p => new CombinationQueryPredicate<IdpClientSecretBasicQueryBuilderDsl>(p, IdpClientSecretBasicQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string> ClientId()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("clientId")),
            p => new CombinationQueryPredicate<IdpClientSecretBasicQueryBuilderDsl>(p, IdpClientSecretBasicQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string> ClientSecret()
        {
            return new ComparisonPredicateBuilder<IdpClientSecretBasicQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("clientSecret")),
            p => new CombinationQueryPredicate<IdpClientSecretBasicQueryBuilderDsl>(p, IdpClientSecretBasicQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
