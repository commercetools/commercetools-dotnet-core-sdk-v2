using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentCustomFieldsNotExtractedWarningQueryBuilderDsl
    {
        public AgentCustomFieldsNotExtractedWarningQueryBuilderDsl()
        {
        }

        public static AgentCustomFieldsNotExtractedWarningQueryBuilderDsl Of()
        {
            return new AgentCustomFieldsNotExtractedWarningQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>(p, AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>(p, AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string> TypeName()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("typeName")),
            p => new CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>(p, AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string> Fields()
        {
            return new ComparableCollectionPredicateBuilder<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("fields")),
            p => new CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>(p, AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl> Labels(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldLabelsQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldLabelsQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("labels"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldLabelsQueryBuilderDsl.Of())),
                AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of);
        }


    }
}
