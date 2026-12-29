// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl
    {
        public AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl()
        {
        }

        public static AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl Of()
        {
            return new AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl>(p, AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl>(p, AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string> TypeName()
        {
            return new ComparisonPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("typeName")),
            p => new CombinationQueryPredicate<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl>(p, AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string> Fields()
        {
            return new ComparableCollectionPredicateBuilder<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("fields")),
            p => new CombinationQueryPredicate<AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl>(p, AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
