using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Projects
{

    public partial class ExternalIdpSettingsQueryBuilderDsl
    {
        public ExternalIdpSettingsQueryBuilderDsl()
        {
        }

        public static ExternalIdpSettingsQueryBuilderDsl Of()
        {
            return new ExternalIdpSettingsQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ExternalIdpSettingsQueryBuilderDsl, string> DiscoveryUrl()
        {
            return new ComparisonPredicateBuilder<ExternalIdpSettingsQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("discoveryUrl")),
            p => new CombinationQueryPredicate<ExternalIdpSettingsQueryBuilderDsl>(p, ExternalIdpSettingsQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<ExternalIdpSettingsQueryBuilderDsl, string> AllowedAudiences()
        {
            return new ComparableCollectionPredicateBuilder<ExternalIdpSettingsQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("allowedAudiences")),
            p => new CombinationQueryPredicate<ExternalIdpSettingsQueryBuilderDsl>(p, ExternalIdpSettingsQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ExternalIdpSettingsQueryBuilderDsl> ClientAuthentication(
            Func<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientCredentialsQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientCredentialsQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ExternalIdpSettingsQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("clientAuthentication"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Projects.IdpClientCredentialsQueryBuilderDsl.Of())),
                ExternalIdpSettingsQueryBuilderDsl.Of);
        }


    }
}
