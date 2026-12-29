// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Agents
{

    public partial class AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl
    {
        public AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl()
        {
        }

        public static AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl Of()
        {
            return new AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl>(p, AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl>(p, AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string> TypeName()
        {
            return new ComparisonPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("typeName")),
            p => new CombinationQueryPredicate<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl>(p, AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string> Fields()
        {
            return new ComparableCollectionPredicateBuilder<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("fields")),
            p => new CombinationQueryPredicate<AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl>(p, AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
