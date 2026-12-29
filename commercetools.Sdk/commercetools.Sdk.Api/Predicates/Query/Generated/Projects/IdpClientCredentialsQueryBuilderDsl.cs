using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Projects
{

    public partial class IdpClientCredentialsQueryBuilderDsl
    {
        public IdpClientCredentialsQueryBuilderDsl()
        {
        }

        public static IdpClientCredentialsQueryBuilderDsl Of()
        {
            return new IdpClientCredentialsQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<IdpClientCredentialsQueryBuilderDsl, string> TokenEndpointAuthMethod()
        {
            return new ComparisonPredicateBuilder<IdpClientCredentialsQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("tokenEndpointAuthMethod")),
            p => new CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl>(p, IdpClientCredentialsQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<IdpClientCredentialsQueryBuilderDsl, string> ClientId()
        {
            return new ComparisonPredicateBuilder<IdpClientCredentialsQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("clientId")),
            p => new CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl>(p, IdpClientCredentialsQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

        public CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl> AsClientSecretBasic(
            Func<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretBasicQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretBasicQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretBasicQueryBuilderDsl.Of()),
                IdpClientCredentialsQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl> AsClientSecretPost(
            Func<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretPostQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretPostQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<IdpClientCredentialsQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientSecretPostQueryBuilderDsl.Of()),
                IdpClientCredentialsQueryBuilderDsl.Of);
        }
    }
}
