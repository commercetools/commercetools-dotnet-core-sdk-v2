using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Projects
{

    public partial class ProjectSetExternalIdpSettingsActionQueryBuilderDsl
    {
        public ProjectSetExternalIdpSettingsActionQueryBuilderDsl()
        {
        }

        public static ProjectSetExternalIdpSettingsActionQueryBuilderDsl Of()
        {
            return new ProjectSetExternalIdpSettingsActionQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<ProjectSetExternalIdpSettingsActionQueryBuilderDsl, string> Action()
        {
            return new ComparisonPredicateBuilder<ProjectSetExternalIdpSettingsActionQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("action")),
            p => new CombinationQueryPredicate<ProjectSetExternalIdpSettingsActionQueryBuilderDsl>(p, ProjectSetExternalIdpSettingsActionQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<ProjectSetExternalIdpSettingsActionQueryBuilderDsl> ExternalIdpSettings(
            Func<commercetools.Sdk.Api.Predicates.Query.Projects.ExternalIdpSettingsQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Projects.ExternalIdpSettingsQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<ProjectSetExternalIdpSettingsActionQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("externalIdpSettings"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Projects.ExternalIdpSettingsQueryBuilderDsl.Of())),
                ProjectSetExternalIdpSettingsActionQueryBuilderDsl.Of);
        }


    }
}
