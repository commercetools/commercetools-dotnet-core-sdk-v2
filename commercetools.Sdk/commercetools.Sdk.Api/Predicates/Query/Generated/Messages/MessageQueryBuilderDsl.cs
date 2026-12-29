using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Messages
{

    public partial class MessageQueryBuilderDsl
    {
        public MessageQueryBuilderDsl()
        {
        }

        public static MessageQueryBuilderDsl Of()
        {
            return new MessageQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, string> Id()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("id")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, long> Version()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, long>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("version")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, DateTime> CreatedAt()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, DateTime>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("createdAt")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, DateTime> LastModifiedAt()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, DateTime>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("lastModifiedAt")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> LastModifiedBy(
            Func<commercetools.Sdk.Api.Predicates.Query.Common.LastModifiedByQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Common.LastModifiedByQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("lastModifiedBy"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Common.LastModifiedByQueryBuilderDsl.Of())),
                MessageQueryBuilderDsl.Of);
        }

        public CombinationQueryPredicate<MessageQueryBuilderDsl> CreatedBy(
            Func<commercetools.Sdk.Api.Predicates.Query.Common.CreatedByQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Common.CreatedByQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("createdBy"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Common.CreatedByQueryBuilderDsl.Of())),
                MessageQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, long> SequenceNumber()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, long>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("sequenceNumber")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> Resource(
            Func<commercetools.Sdk.Api.Predicates.Query.Common.ReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Common.ReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("resource"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Common.ReferenceQueryBuilderDsl.Of())),
                MessageQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, long> ResourceVersion()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, long>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("resourceVersion")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<MessageQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<MessageQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<MessageQueryBuilderDsl>(p, MessageQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> ResourceUserProvidedIdentifiers(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.UserProvidedIdentifiersQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.UserProvidedIdentifiersQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("resourceUserProvidedIdentifiers"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.UserProvidedIdentifiersQueryBuilderDsl.Of())),
                MessageQueryBuilderDsl.Of);
        }


        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalFlowApproved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowApprovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowApprovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowApprovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalFlowCompleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCompletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCompletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCompletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalFlowCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalFlowRejected(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowRejectedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowRejectedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalFlowRejectedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleApproversSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleApproversSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleApproversSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleApproversSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleDescriptionSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleDescriptionSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleDescriptionSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleDescriptionSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRulePredicateSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRulePredicateSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRulePredicateSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRulePredicateSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleRequestersSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleRequestersSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleRequestersSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleRequestersSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsApprovalRuleStatusSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleStatusSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleStatusSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ApprovalRuleStatusSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRoleBuyerAssignableChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleBuyerAssignableChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleBuyerAssignableChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleBuyerAssignableChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRoleCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRoleDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRoleNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRoleNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRolePermissionAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRolePermissionRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsAssociateRolePermissionsSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionsSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionsSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.AssociateRolePermissionsSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitApprovalRuleModeChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitApprovalRuleModeChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitApprovalRuleModeChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitApprovalRuleModeChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAssociateAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAssociateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAssociateModeChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateModeChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateModeChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateModeChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAssociateRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociateRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitAssociatesSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociatesSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociatesSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitAssociatesSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitBillingAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitBillingAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitBillingAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitContactEmailSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitContactEmailSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitContactEmailSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitContactEmailSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomerGroupAssignmentAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomerGroupAssignmentRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitCustomerGroupAssignmentsSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentsSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentsSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitCustomerGroupAssignmentsSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitDefaultBillingAddressSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultBillingAddressSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultBillingAddressSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultBillingAddressSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitDefaultShippingAddressSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultShippingAddressSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultShippingAddressSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDefaultShippingAddressSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitNameChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitNameChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitNameChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitNameChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitParentChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitParentChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitParentChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitParentChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitShippingAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitShippingAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitShippingAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitStatusChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStatusChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStatusChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStatusChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitStoreAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitStoreModeChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreModeChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreModeChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreModeChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitStoreRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoreRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitStoresSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoresSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoresSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitStoresSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitTopLevelUnitSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTopLevelUnitSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTopLevelUnitSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTopLevelUnitSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsBusinessUnitTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.BusinessUnitTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartDiscountCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartDiscountDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartDiscountStoreAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartDiscountStoreRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoreRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartDiscountStoresSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoresSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoresSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartDiscountStoresSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartEstimatedDeliverySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartEstimatedDeliverySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartEstimatedDeliverySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartEstimatedDeliverySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartFrozen(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartFrozenMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartFrozenMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartFrozenMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartLocked(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartLockedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartLockedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartLockedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartPurchaseOrderNumberSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartPurchaseOrderNumberSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartPurchaseOrderNumberSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartPurchaseOrderNumberSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartUnfrozen(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartUnfrozenMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartUnfrozenMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartUnfrozenMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCartUnlocked(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CartUnlockedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CartUnlockedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CartUnlockedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCategoryCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CategoryCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CategoryCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CategoryCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCategorySlugChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CategorySlugChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CategorySlugChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CategorySlugChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerBillingAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerBillingAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerBillingAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCompanyNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCompanyNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCompanyNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCompanyNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerDateOfBirthSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDateOfBirthSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDateOfBirthSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDateOfBirthSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerDefaultBillingAddressSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultBillingAddressSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultBillingAddressSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultBillingAddressSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerDefaultShippingAddressSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultShippingAddressSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultShippingAddressSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDefaultShippingAddressSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerEmailChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerEmailTokenCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailTokenCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailTokenCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailTokenCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerEmailVerified(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailVerifiedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailVerifiedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerEmailVerifiedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerExternalIdSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerExternalIdSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerExternalIdSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerExternalIdSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerFirstNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerFirstNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerFirstNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerFirstNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupAssignmentAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupAssignmentRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupAssignmentsSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentsSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentsSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupAssignmentsSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerGroupSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerGroupSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerLastNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerLastNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerLastNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerLastNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerPasswordTokenCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordTokenCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordTokenCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordTokenCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerPasswordUpdated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordUpdatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordUpdatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerPasswordUpdatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerShippingAddressAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerShippingAddressRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerShippingAddressRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerStoresSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerStoresSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerStoresSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerStoresSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsCustomerTitleSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerTitleSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.CustomerTitleSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.CustomerTitleSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountCodeCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountCodeDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountCodeKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountCodeKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountGroupCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountGroupDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountGroupIsActiveSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupIsActiveSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupIsActiveSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupIsActiveSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountGroupKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsDiscountGroupSortOrderSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupSortOrderSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupSortOrderSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.DiscountGroupSortOrderSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryOutOfStock(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryOutOfStockMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryOutOfStockMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryOutOfStockMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryQuantitySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryQuantitySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryQuantitySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryQuantitySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryReorderPoint(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReorderPointMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReorderPointMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReorderPointMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntryReservationExpirationInMinutesSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReservationExpirationInMinutesSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReservationExpirationInMinutesSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntryReservationExpirationInMinutesSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsInventoryEntrySafetyStock(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntrySafetyStockMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntrySafetyStockMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.InventoryEntrySafetyStockMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsOrderMessage(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.OrderMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.OrderMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.OrderMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsOrderPaymentAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsOrderPaymentRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.OrderPaymentRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentInteractionAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInteractionAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInteractionAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInteractionAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentInterfaceIdSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInterfaceIdSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInterfaceIdSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentInterfaceIdSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodDefaultSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDefaultSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDefaultSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDefaultSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoInterfaceAccountSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceAccountSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceAccountSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceAccountSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoInterfaceSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoInterfaceSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoMethodSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoMethodSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoMethodSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoMethodSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInfoTokenSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoTokenSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoTokenSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInfoTokenSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodInterfaceAccountSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInterfaceAccountSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInterfaceAccountSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodInterfaceAccountSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodMethodSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodMethodSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodMethodSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodMethodSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodPaymentInterfaceSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentInterfaceSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentInterfaceSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentInterfaceSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentMethodPaymentMethodStatusSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentMethodStatusSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentMethodStatusSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentMethodPaymentMethodStatusSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentStatusInterfaceCodeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusInterfaceCodeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusInterfaceCodeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusInterfaceCodeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentStatusStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentStatusStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentTransactionAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentTransactionInterfaceIdSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionInterfaceIdSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionInterfaceIdSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionInterfaceIdSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsPaymentTransactionStateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionStateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionStateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.PaymentTransactionStateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductAddedToCategory(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductAddedToCategoryMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductAddedToCategoryMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductAddedToCategoryMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductImageAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductImageAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductImageAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductImageAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceCustomFieldsRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceCustomFieldsSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceCustomFieldsSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceDiscountsSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceDiscountsSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceDiscountsSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceDiscountsSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceExternalDiscountSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceExternalDiscountSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceExternalDiscountSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceExternalDiscountSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceModeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceModeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceModeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceModeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPriceRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPriceRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPricesSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPricesSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPricesSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPricesSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductPublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductPublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductPublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductRemovedFromCategory(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductRemovedFromCategoryMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductRemovedFromCategoryMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductRemovedFromCategoryMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductRevertedStagedChanges(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductRevertedStagedChangesMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductRevertedStagedChangesMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductRevertedStagedChangesMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionProductAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionProductExcluded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductExcludedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductExcludedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductExcludedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionProductRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionProductRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionVariantExclusionChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantExclusionChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantExclusionChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantExclusionChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSelectionVariantSelectionChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantSelectionChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantSelectionChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSelectionVariantSelectionChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductSlugChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSlugChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductSlugChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductSlugChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringDescriptionSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDescriptionSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDescriptionSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringDescriptionSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringImageAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImageAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImageAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImageAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringImagesSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImagesSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImagesSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringImagesSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringPublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringPublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringPublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringPublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringSlugSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringSlugSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringSlugSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringSlugSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductTailoringUnpublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringUnpublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringUnpublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductTailoringUnpublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductUnpublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductUnpublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductUnpublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductUnpublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductVariantAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductVariantDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductVariantTailoringAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsProductVariantTailoringRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ProductVariantTailoringRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteCustomerChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCustomerChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCustomerChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteCustomerChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRenegotiationRequested(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRenegotiationRequestedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRenegotiationRequestedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRenegotiationRequestedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRequestCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRequestCustomerChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCustomerChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCustomerChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestCustomerChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRequestDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRequestStateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteRequestStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteRequestStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteStateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsQuoteStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.QuoteStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCustomFieldAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCustomFieldChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCustomFieldRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomFieldRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCustomTypeRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderCustomTypeSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderCustomTypeSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderExpiresAtSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderExpiresAtSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderExpiresAtSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderExpiresAtSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderFailed(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderFailedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderFailedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderFailedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderNowRequested(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderNowRequestedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderNowRequestedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderNowRequestedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderScheduleSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderScheduleSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderScheduleSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderScheduleSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderStartsAtSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStartsAtSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStartsAtSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStartsAtSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderStateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsRecurringOrderStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.RecurringOrderStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsReviewCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ReviewCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsReviewRatingSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewRatingSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewRatingSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ReviewRatingSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsReviewStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ReviewStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ReviewStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsShoppingListMessage(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.ShoppingListMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.ShoppingListMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.ShoppingListMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteSellerCommentSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteSellerCommentSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteSellerCommentSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteSellerCommentSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteStateChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteStateTransition(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateTransitionMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateTransitionMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteStateTransitionMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStagedQuoteValidToSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteValidToSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteValidToSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StagedQuoteValidToSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceActiveChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceActiveChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceActiveChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceActiveChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceDiscountSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDiscountSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDiscountSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceDiscountSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceExternalDiscountSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceExternalDiscountSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceExternalDiscountSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceExternalDiscountSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceStagedChangesApplied(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesAppliedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesAppliedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesAppliedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceStagedChangesRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceStagedChangesRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceTaxBasisSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTaxBasisSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTaxBasisSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTaxBasisSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceTierAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceTierRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTierRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceTiersSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTiersSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTiersSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceTiersSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceValidFromAndUntilSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromAndUntilSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromAndUntilSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromAndUntilSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceValidFromSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidFromSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceValidUntilSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidUntilSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidUntilSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValidUntilSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStandalonePriceValueChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValueChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValueChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StandalonePriceValueChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreCheckoutUrlTemplateSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCheckoutUrlTemplateSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCheckoutUrlTemplateSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreCheckoutUrlTemplateSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreContactUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreContactUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreContactUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreContactUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreCookiePolicyUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCookiePolicyUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCookiePolicyUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreCookiePolicyUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreCountriesChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCountriesChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCountriesChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreCountriesChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreDistributionChannelsChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreDistributionChannelsChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreDistributionChannelsChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreDistributionChannelsChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreFaqUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreFaqUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreFaqUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreFaqUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreImprintUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreImprintUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreImprintUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreImprintUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreLanguagesChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreLanguagesChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreLanguagesChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreLanguagesChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreNameSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreNameSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreNameSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreNameSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreOrderUrlTemplateSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreOrderUrlTemplateSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreOrderUrlTemplateSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreOrderUrlTemplateSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStorePrivacyPolicyUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StorePrivacyPolicyUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StorePrivacyPolicyUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StorePrivacyPolicyUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreProductSelectionsChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreProductSelectionsChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreProductSelectionsChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreProductSelectionsChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreRefundPolicyUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreRefundPolicyUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreRefundPolicyUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreRefundPolicyUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreShippingPolicyUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreShippingPolicyUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreShippingPolicyUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreShippingPolicyUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreSupplyChannelsChanged(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreSupplyChannelsChangedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreSupplyChannelsChangedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreSupplyChannelsChangedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsStoreTermsOfServiceUrlSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.StoreTermsOfServiceUrlSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.StoreTermsOfServiceUrlSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.StoreTermsOfServiceUrlSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantCreated(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantCreatedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantCreatedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantCreatedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantDeleted(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantDeletedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantDeletedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantDeletedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantImageAdded(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantImageAddedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantImageAddedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantImageAddedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantImagesSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantImagesSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantImagesSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantImagesSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantKeySet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantKeySetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantKeySetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantKeySetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantPublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantPublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantPublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantPublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantSkuSet(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantSkuSetMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantSkuSetMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantSkuSetMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantStagedChangesRemoved(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantStagedChangesRemovedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantStagedChangesRemovedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantStagedChangesRemovedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<MessageQueryBuilderDsl> AsVariantUnpublished(
            Func<commercetools.Sdk.Api.Predicates.Query.Messages.VariantUnpublishedMessageQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Messages.VariantUnpublishedMessageQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<MessageQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Messages.VariantUnpublishedMessageQueryBuilderDsl.Of()),
                MessageQueryBuilderDsl.Of);
        }
    }
}
