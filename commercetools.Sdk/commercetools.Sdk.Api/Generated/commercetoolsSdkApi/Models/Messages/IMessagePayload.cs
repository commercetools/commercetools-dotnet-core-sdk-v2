using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Messages
{
    [TypeDiscriminator(nameof(Type))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.Messages.MessagePayload))]
    [SubTypeDiscriminator("ApprovalFlowApproved", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalFlowApprovedMessagePayload))]
    [SubTypeDiscriminator("ApprovalFlowCompleted", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalFlowCompletedMessagePayload))]
    [SubTypeDiscriminator("ApprovalFlowCreated", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalFlowCreatedMessagePayload))]
    [SubTypeDiscriminator("ApprovalFlowRejected", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalFlowRejectedMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleApproversSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleApproversSetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleCreated", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleCreatedMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleDescriptionSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleDescriptionSetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleKeySet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleKeySetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleNameSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleNameSetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRulePredicateSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRulePredicateSetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleRequestersSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleRequestersSetMessagePayload))]
    [SubTypeDiscriminator("ApprovalRuleStatusSet", typeof(commercetools.Sdk.Api.Models.Messages.ApprovalRuleStatusSetMessagePayload))]
    [SubTypeDiscriminator("AssociateRoleBuyerAssignableChanged", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRoleBuyerAssignableChangedMessagePayload))]
    [SubTypeDiscriminator("AssociateRoleCreated", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRoleCreatedMessagePayload))]
    [SubTypeDiscriminator("AssociateRoleDeleted", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRoleDeletedMessagePayload))]
    [SubTypeDiscriminator("AssociateRoleNameSet", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRoleNameSetMessagePayload))]
    [SubTypeDiscriminator("AssociateRolePermissionAdded", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionAddedMessagePayload))]
    [SubTypeDiscriminator("AssociateRolePermissionRemoved", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionRemovedMessagePayload))]
    [SubTypeDiscriminator("AssociateRolePermissionsSet", typeof(commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionsSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitApprovalRuleModeChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitApprovalRuleModeChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAssociateAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAssociateChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAssociateModeChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateModeChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAssociateRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitAssociatesSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociatesSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitBillingAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitBillingAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitContactEmailSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitContactEmailSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCreated", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCreatedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomerGroupAssignmentAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomerGroupAssignmentRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomerGroupAssignmentsSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentsSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitDefaultBillingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultBillingAddressSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitDefaultShippingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultShippingAddressSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitDeleted", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitDeletedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitNameChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitNameChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitParentChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitParentChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitShippingAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitShippingAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitStatusChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitStatusChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitStoreAdded", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreAddedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitStoreModeChanged", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreModeChangedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitStoreRemoved", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreRemovedMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitStoresSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitStoresSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitTopLevelUnitSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitTopLevelUnitSetMessagePayload))]
    [SubTypeDiscriminator("BusinessUnitTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.BusinessUnitTypeSetMessagePayload))]
    [SubTypeDiscriminator("CartDiscountCreated", typeof(commercetools.Sdk.Api.Models.Messages.CartDiscountCreatedMessagePayload))]
    [SubTypeDiscriminator("CartDiscountDeleted", typeof(commercetools.Sdk.Api.Models.Messages.CartDiscountDeletedMessagePayload))]
    [SubTypeDiscriminator("CartDiscountStoreAdded", typeof(commercetools.Sdk.Api.Models.Messages.CartDiscountStoreAddedMessagePayload))]
    [SubTypeDiscriminator("CartDiscountStoreRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CartDiscountStoreRemovedMessagePayload))]
    [SubTypeDiscriminator("CartDiscountStoresSet", typeof(commercetools.Sdk.Api.Models.Messages.CartDiscountStoresSetMessagePayload))]
    [SubTypeDiscriminator("CartEstimatedDeliverySet", typeof(commercetools.Sdk.Api.Models.Messages.CartEstimatedDeliverySetMessagePayload))]
    [SubTypeDiscriminator("CartFrozen", typeof(commercetools.Sdk.Api.Models.Messages.CartFrozenMessagePayload))]
    [SubTypeDiscriminator("CartLocked", typeof(commercetools.Sdk.Api.Models.Messages.CartLockedMessagePayload))]
    [SubTypeDiscriminator("CartPurchaseOrderNumberSet", typeof(commercetools.Sdk.Api.Models.Messages.CartPurchaseOrderNumberSetMessagePayload))]
    [SubTypeDiscriminator("CartUnfrozen", typeof(commercetools.Sdk.Api.Models.Messages.CartUnfrozenMessagePayload))]
    [SubTypeDiscriminator("CartUnlocked", typeof(commercetools.Sdk.Api.Models.Messages.CartUnlockedMessagePayload))]
    [SubTypeDiscriminator("CategoryCreated", typeof(commercetools.Sdk.Api.Models.Messages.CategoryCreatedMessagePayload))]
    [SubTypeDiscriminator("CategorySlugChanged", typeof(commercetools.Sdk.Api.Models.Messages.CategorySlugChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressChanged", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("CustomerAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerBillingAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerBillingAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerCompanyNameSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCompanyNameSetMessagePayload))]
    [SubTypeDiscriminator("CustomerCreated", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCreatedMessagePayload))]
    [SubTypeDiscriminator("CustomerCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("CustomerDateOfBirthSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerDateOfBirthSetMessagePayload))]
    [SubTypeDiscriminator("CustomerDefaultBillingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerDefaultBillingAddressSetMessagePayload))]
    [SubTypeDiscriminator("CustomerDefaultShippingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerDefaultShippingAddressSetMessagePayload))]
    [SubTypeDiscriminator("CustomerDeleted", typeof(commercetools.Sdk.Api.Models.Messages.CustomerDeletedMessagePayload))]
    [SubTypeDiscriminator("CustomerEmailChanged", typeof(commercetools.Sdk.Api.Models.Messages.CustomerEmailChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerEmailTokenCreated", typeof(commercetools.Sdk.Api.Models.Messages.CustomerEmailTokenCreatedMessagePayload))]
    [SubTypeDiscriminator("CustomerEmailVerified", typeof(commercetools.Sdk.Api.Models.Messages.CustomerEmailVerifiedMessagePayload))]
    [SubTypeDiscriminator("CustomerExternalIdSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerExternalIdSetMessagePayload))]
    [SubTypeDiscriminator("CustomerFirstNameSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerFirstNameSetMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupAssignmentAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupAssignmentRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupAssignmentsSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentsSetMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("CustomerGroupSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerGroupSetMessagePayload))]
    [SubTypeDiscriminator("CustomerLastNameSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerLastNameSetMessagePayload))]
    [SubTypeDiscriminator("CustomerPasswordTokenCreated", typeof(commercetools.Sdk.Api.Models.Messages.CustomerPasswordTokenCreatedMessagePayload))]
    [SubTypeDiscriminator("CustomerPasswordUpdated", typeof(commercetools.Sdk.Api.Models.Messages.CustomerPasswordUpdatedMessagePayload))]
    [SubTypeDiscriminator("CustomerShippingAddressAdded", typeof(commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressAddedMessagePayload))]
    [SubTypeDiscriminator("CustomerShippingAddressRemoved", typeof(commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressRemovedMessagePayload))]
    [SubTypeDiscriminator("CustomerStoresSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerStoresSetMessagePayload))]
    [SubTypeDiscriminator("CustomerTitleSet", typeof(commercetools.Sdk.Api.Models.Messages.CustomerTitleSetMessagePayload))]
    [SubTypeDiscriminator("CustomLineItemStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.CustomLineItemStateTransitionMessagePayload))]
    [SubTypeDiscriminator("DeliveryAdded", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryAddedMessagePayload))]
    [SubTypeDiscriminator("DeliveryAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryAddressSetMessagePayload))]
    [SubTypeDiscriminator("DeliveryCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("DeliveryCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("DeliveryCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("DeliveryCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("DeliveryCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("DeliveryItemsUpdated", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryItemsUpdatedMessagePayload))]
    [SubTypeDiscriminator("DeliveryRemoved", typeof(commercetools.Sdk.Api.Models.Messages.DeliveryRemovedMessagePayload))]
    [SubTypeDiscriminator("DiscountCodeCreated", typeof(commercetools.Sdk.Api.Models.Messages.DiscountCodeCreatedMessagePayload))]
    [SubTypeDiscriminator("DiscountCodeDeleted", typeof(commercetools.Sdk.Api.Models.Messages.DiscountCodeDeletedMessagePayload))]
    [SubTypeDiscriminator("DiscountCodeKeySet", typeof(commercetools.Sdk.Api.Models.Messages.DiscountCodeKeySetMessagePayload))]
    [SubTypeDiscriminator("DiscountGroupCreated", typeof(commercetools.Sdk.Api.Models.Messages.DiscountGroupCreatedMessagePayload))]
    [SubTypeDiscriminator("DiscountGroupDeleted", typeof(commercetools.Sdk.Api.Models.Messages.DiscountGroupDeletedMessagePayload))]
    [SubTypeDiscriminator("DiscountGroupIsActiveSet", typeof(commercetools.Sdk.Api.Models.Messages.DiscountGroupIsActiveSetMessagePayload))]
    [SubTypeDiscriminator("DiscountGroupKeySet", typeof(commercetools.Sdk.Api.Models.Messages.DiscountGroupKeySetMessagePayload))]
    [SubTypeDiscriminator("DiscountGroupSortOrderSet", typeof(commercetools.Sdk.Api.Models.Messages.DiscountGroupSortOrderSetMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryCreated", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryCreatedMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryDeleted", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryDeletedMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryOutOfStock", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryOutOfStockMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryQuantitySet", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryQuantitySetMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryReorderPoint", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryReorderPointMessagePayload))]
    [SubTypeDiscriminator("InventoryEntryReservationExpirationInMinutesSet", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntryReservationExpirationInMinutesSetMessagePayload))]
    [SubTypeDiscriminator("InventoryEntrySafetyStock", typeof(commercetools.Sdk.Api.Models.Messages.InventoryEntrySafetyStockMessagePayload))]
    [SubTypeDiscriminator("LineItemStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.LineItemStateTransitionMessagePayload))]
    [SubTypeDiscriminator("OrderBillingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderBillingAddressSetMessagePayload))]
    [SubTypeDiscriminator("OrderBusinessUnitSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderBusinessUnitSetMessagePayload))]
    [SubTypeDiscriminator("OrderCreated", typeof(commercetools.Sdk.Api.Models.Messages.OrderCreatedMessagePayload))]
    [SubTypeDiscriminator("OrderCreatedFromRecurringOrder", typeof(commercetools.Sdk.Api.Models.Messages.OrderCreatedFromRecurringOrderMessagePayload))]
    [SubTypeDiscriminator("OrderCustomerEmailSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomerEmailSetMessagePayload))]
    [SubTypeDiscriminator("OrderCustomerGroupSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomerGroupSetMessagePayload))]
    [SubTypeDiscriminator("OrderCustomerSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomerSetMessagePayload))]
    [SubTypeDiscriminator("OrderCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomLineItemAdded", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemAddedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomLineItemDiscountSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemDiscountSetMessagePayload))]
    [SubTypeDiscriminator("OrderCustomLineItemQuantityChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemQuantityChangedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomLineItemRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("OrderDeleted", typeof(commercetools.Sdk.Api.Models.Messages.OrderDeletedMessagePayload))]
    [SubTypeDiscriminator("OrderDiscountCodeAdded", typeof(commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeAddedMessagePayload))]
    [SubTypeDiscriminator("OrderDiscountCodeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderDiscountCodeStateSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeStateSetMessagePayload))]
    [SubTypeDiscriminator("OrderEditApplied", typeof(commercetools.Sdk.Api.Models.Messages.OrderEditAppliedMessagePayload))]
    [SubTypeDiscriminator("OrderEstimatedDeliverySet", typeof(commercetools.Sdk.Api.Models.Messages.OrderEstimatedDeliverySetMessagePayload))]
    [SubTypeDiscriminator("OrderImported", typeof(commercetools.Sdk.Api.Models.Messages.OrderImportedMessagePayload))]
    [SubTypeDiscriminator("OrderLineItemAdded", typeof(commercetools.Sdk.Api.Models.Messages.OrderLineItemAddedMessagePayload))]
    [SubTypeDiscriminator("OrderLineItemDiscountSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderLineItemDiscountSetMessagePayload))]
    [SubTypeDiscriminator("OrderLineItemDistributionChannelSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderLineItemDistributionChannelSetMessagePayload))]
    [SubTypeDiscriminator("OrderLineItemRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderLineItemRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderPaymentAdded", typeof(commercetools.Sdk.Api.Models.Messages.OrderPaymentAddedMessagePayload))]
    [SubTypeDiscriminator("OrderPaymentRemoved", typeof(commercetools.Sdk.Api.Models.Messages.OrderPaymentRemovedMessagePayload))]
    [SubTypeDiscriminator("OrderPaymentStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderPaymentStateChangedMessagePayload))]
    [SubTypeDiscriminator("OrderPurchaseOrderNumberSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderPurchaseOrderNumberSetMessagePayload))]
    [SubTypeDiscriminator("OrderReturnShipmentStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderReturnShipmentStateChangedMessagePayload))]
    [SubTypeDiscriminator("OrderShipmentStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderShipmentStateChangedMessagePayload))]
    [SubTypeDiscriminator("OrderShippingAddressSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderShippingAddressSetMessagePayload))]
    [SubTypeDiscriminator("OrderShippingInfoSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderShippingInfoSetMessagePayload))]
    [SubTypeDiscriminator("OrderShippingRateInputSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderShippingRateInputSetMessagePayload))]
    [SubTypeDiscriminator("OrderStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.OrderStateChangedMessagePayload))]
    [SubTypeDiscriminator("OrderStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.OrderStateTransitionMessagePayload))]
    [SubTypeDiscriminator("OrderStoreSet", typeof(commercetools.Sdk.Api.Models.Messages.OrderStoreSetMessagePayload))]
    [SubTypeDiscriminator("ParcelAddedToDelivery", typeof(commercetools.Sdk.Api.Models.Messages.ParcelAddedToDeliveryMessagePayload))]
    [SubTypeDiscriminator("ParcelItemsUpdated", typeof(commercetools.Sdk.Api.Models.Messages.ParcelItemsUpdatedMessagePayload))]
    [SubTypeDiscriminator("ParcelMeasurementsUpdated", typeof(commercetools.Sdk.Api.Models.Messages.ParcelMeasurementsUpdatedMessagePayload))]
    [SubTypeDiscriminator("ParcelRemovedFromDelivery", typeof(commercetools.Sdk.Api.Models.Messages.ParcelRemovedFromDeliveryMessagePayload))]
    [SubTypeDiscriminator("ParcelTrackingDataUpdated", typeof(commercetools.Sdk.Api.Models.Messages.ParcelTrackingDataUpdatedMessagePayload))]
    [SubTypeDiscriminator("PaymentCreated", typeof(commercetools.Sdk.Api.Models.Messages.PaymentCreatedMessagePayload))]
    [SubTypeDiscriminator("PaymentInteractionAdded", typeof(commercetools.Sdk.Api.Models.Messages.PaymentInteractionAddedMessagePayload))]
    [SubTypeDiscriminator("PaymentInterfaceIdSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentInterfaceIdSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCreated", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCreatedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodDefaultSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodDefaultSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodDeleted", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodDeletedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoInterfaceAccountSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceAccountSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoInterfaceSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoMethodSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoMethodSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoNameSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoNameSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInfoTokenSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoTokenSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodInterfaceAccountSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodInterfaceAccountSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodKeySet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodKeySetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodMethodSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodMethodSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodNameSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodNameSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodPaymentInterfaceSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentInterfaceSetMessagePayload))]
    [SubTypeDiscriminator("PaymentMethodPaymentMethodStatusSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentMethodStatusSetMessagePayload))]
    [SubTypeDiscriminator("PaymentStatusInterfaceCodeSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentStatusInterfaceCodeSetMessagePayload))]
    [SubTypeDiscriminator("PaymentStatusStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.PaymentStatusStateTransitionMessagePayload))]
    [SubTypeDiscriminator("PaymentTransactionAdded", typeof(commercetools.Sdk.Api.Models.Messages.PaymentTransactionAddedMessagePayload))]
    [SubTypeDiscriminator("PaymentTransactionInterfaceIdSet", typeof(commercetools.Sdk.Api.Models.Messages.PaymentTransactionInterfaceIdSetMessagePayload))]
    [SubTypeDiscriminator("PaymentTransactionStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.PaymentTransactionStateChangedMessagePayload))]
    [SubTypeDiscriminator("ProductAddedToCategory", typeof(commercetools.Sdk.Api.Models.Messages.ProductAddedToCategoryMessagePayload))]
    [SubTypeDiscriminator("ProductCreated", typeof(commercetools.Sdk.Api.Models.Messages.ProductCreatedMessagePayload))]
    [SubTypeDiscriminator("ProductDeleted", typeof(commercetools.Sdk.Api.Models.Messages.ProductDeletedMessagePayload))]
    [SubTypeDiscriminator("ProductImageAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductImageAddedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceAddedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceChanged", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceChangedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceCustomFieldsRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsRemovedMessagePayload))]
    [SubTypeDiscriminator("ProductPriceCustomFieldsSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsSetMessagePayload))]
    [SubTypeDiscriminator("ProductPriceDiscountsSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceDiscountsSetMessagePayload))]
    [SubTypeDiscriminator("ProductPriceExternalDiscountSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceExternalDiscountSetMessagePayload))]
    [SubTypeDiscriminator("ProductPriceKeySet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceKeySetMessagePayload))]
    [SubTypeDiscriminator("ProductPriceModeSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceModeSetMessagePayload))]
    [SubTypeDiscriminator("ProductPriceRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ProductPriceRemovedMessagePayload))]
    [SubTypeDiscriminator("ProductPricesSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductPricesSetMessagePayload))]
    [SubTypeDiscriminator("ProductPublished", typeof(commercetools.Sdk.Api.Models.Messages.ProductPublishedMessagePayload))]
    [SubTypeDiscriminator("ProductRemovedFromCategory", typeof(commercetools.Sdk.Api.Models.Messages.ProductRemovedFromCategoryMessagePayload))]
    [SubTypeDiscriminator("ProductRevertedStagedChanges", typeof(commercetools.Sdk.Api.Models.Messages.ProductRevertedStagedChangesMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionCreated", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionCreatedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionDeleted", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionDeletedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionProductAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionProductAddedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionProductExcluded", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionProductExcludedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionProductRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionProductRemovedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionVariantExclusionChanged", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantExclusionChangedMessagePayload))]
    [SubTypeDiscriminator("ProductSelectionVariantSelectionChanged", typeof(commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantSelectionChangedMessagePayload))]
    [SubTypeDiscriminator("ProductSlugChanged", typeof(commercetools.Sdk.Api.Models.Messages.ProductSlugChangedMessagePayload))]
    [SubTypeDiscriminator("ProductStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.ProductStateTransitionMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringCreated", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringCreatedMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringDeleted", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringDeletedMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringDescriptionSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringDescriptionSetMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringImageAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringImageAddedMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringImagesSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringImagesSetMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringKeySet", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringKeySetMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringNameSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringNameSetMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringPublished", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringPublishedMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringSlugSet", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringSlugSetMessagePayload))]
    [SubTypeDiscriminator("ProductTailoringUnpublished", typeof(commercetools.Sdk.Api.Models.Messages.ProductTailoringUnpublishedMessagePayload))]
    [SubTypeDiscriminator("ProductUnpublished", typeof(commercetools.Sdk.Api.Models.Messages.ProductUnpublishedMessagePayload))]
    [SubTypeDiscriminator("ProductVariantAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductVariantAddedMessagePayload))]
    [SubTypeDiscriminator("ProductVariantDeleted", typeof(commercetools.Sdk.Api.Models.Messages.ProductVariantDeletedMessagePayload))]
    [SubTypeDiscriminator("ProductVariantTailoringAdded", typeof(commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringAddedMessagePayload))]
    [SubTypeDiscriminator("ProductVariantTailoringRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringRemovedMessagePayload))]
    [SubTypeDiscriminator("QuoteCreated", typeof(commercetools.Sdk.Api.Models.Messages.QuoteCreatedMessagePayload))]
    [SubTypeDiscriminator("QuoteCustomerChanged", typeof(commercetools.Sdk.Api.Models.Messages.QuoteCustomerChangedMessagePayload))]
    [SubTypeDiscriminator("QuoteDeleted", typeof(commercetools.Sdk.Api.Models.Messages.QuoteDeletedMessagePayload))]
    [SubTypeDiscriminator("QuoteRenegotiationRequested", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRenegotiationRequestedMessagePayload))]
    [SubTypeDiscriminator("QuoteRequestCreated", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRequestCreatedMessagePayload))]
    [SubTypeDiscriminator("QuoteRequestCustomerChanged", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRequestCustomerChangedMessagePayload))]
    [SubTypeDiscriminator("QuoteRequestDeleted", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRequestDeletedMessagePayload))]
    [SubTypeDiscriminator("QuoteRequestStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRequestStateChangedMessagePayload))]
    [SubTypeDiscriminator("QuoteRequestStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.QuoteRequestStateTransitionMessagePayload))]
    [SubTypeDiscriminator("QuoteStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.QuoteStateChangedMessagePayload))]
    [SubTypeDiscriminator("QuoteStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.QuoteStateTransitionMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCreated", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCreatedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCustomFieldAdded", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldAddedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCustomFieldChanged", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldChangedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCustomFieldRemoved", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldRemovedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCustomTypeRemoved", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeRemovedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderCustomTypeSet", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeSetMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderDeleted", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderDeletedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderExpiresAtSet", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderExpiresAtSetMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderFailed", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderFailedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderKeySet", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderKeySetMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderNowRequested", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderNowRequestedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderScheduleSet", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderScheduleSetMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderStartsAtSet", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderStartsAtSetMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderStateChangedMessagePayload))]
    [SubTypeDiscriminator("RecurringOrderStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.RecurringOrderStateTransitionMessagePayload))]
    [SubTypeDiscriminator("ReturnInfoAdded", typeof(commercetools.Sdk.Api.Models.Messages.ReturnInfoAddedMessagePayload))]
    [SubTypeDiscriminator("ReturnInfoSet", typeof(commercetools.Sdk.Api.Models.Messages.ReturnInfoSetMessagePayload))]
    [SubTypeDiscriminator("ReviewCreated", typeof(commercetools.Sdk.Api.Models.Messages.ReviewCreatedMessagePayload))]
    [SubTypeDiscriminator("ReviewRatingSet", typeof(commercetools.Sdk.Api.Models.Messages.ReviewRatingSetMessagePayload))]
    [SubTypeDiscriminator("ReviewStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.ReviewStateTransitionMessagePayload))]
    [SubTypeDiscriminator("ShoppingListLineItemAdded", typeof(commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemAddedMessagePayload))]
    [SubTypeDiscriminator("ShoppingListLineItemRemoved", typeof(commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemRemovedMessagePayload))]
    [SubTypeDiscriminator("ShoppingListStoreSet", typeof(commercetools.Sdk.Api.Models.Messages.ShoppingListStoreSetMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteCreated", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteCreatedMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteDeleted", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteDeletedMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteSellerCommentSet", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteSellerCommentSetMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteStateChanged", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteStateChangedMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteStateTransition", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteStateTransitionMessagePayload))]
    [SubTypeDiscriminator("StagedQuoteValidToSet", typeof(commercetools.Sdk.Api.Models.Messages.StagedQuoteValidToSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceActiveChanged", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceActiveChangedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceCreated", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceCreatedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceDeleted", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceDeletedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceDiscountSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceDiscountSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceExternalDiscountSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceExternalDiscountSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceKeySet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceKeySetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceStagedChangesApplied", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesAppliedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceStagedChangesRemoved", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesRemovedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceTaxBasisSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceTaxBasisSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceTierAdded", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceTierAddedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceTierRemoved", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceTierRemovedMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceTiersSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceTiersSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceValidFromAndUntilSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromAndUntilSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceValidFromSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceValidUntilSet", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceValidUntilSetMessagePayload))]
    [SubTypeDiscriminator("StandalonePriceValueChanged", typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceValueChangedMessagePayload))]
    [SubTypeDiscriminator("StoreCheckoutUrlTemplateSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreCheckoutUrlTemplateSetMessagePayload))]
    [SubTypeDiscriminator("StoreContactUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreContactUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreCookiePolicyUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreCookiePolicyUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreCountriesChanged", typeof(commercetools.Sdk.Api.Models.Messages.StoreCountriesChangedMessagePayload))]
    [SubTypeDiscriminator("StoreCreated", typeof(commercetools.Sdk.Api.Models.Messages.StoreCreatedMessagePayload))]
    [SubTypeDiscriminator("StoreDeleted", typeof(commercetools.Sdk.Api.Models.Messages.StoreDeletedMessagePayload))]
    [SubTypeDiscriminator("StoreDistributionChannelsChanged", typeof(commercetools.Sdk.Api.Models.Messages.StoreDistributionChannelsChangedMessagePayload))]
    [SubTypeDiscriminator("StoreFaqUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreFaqUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreImprintUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreImprintUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreLanguagesChanged", typeof(commercetools.Sdk.Api.Models.Messages.StoreLanguagesChangedMessagePayload))]
    [SubTypeDiscriminator("StoreNameSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreNameSetMessagePayload))]
    [SubTypeDiscriminator("StoreOrderUrlTemplateSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreOrderUrlTemplateSetMessagePayload))]
    [SubTypeDiscriminator("StorePrivacyPolicyUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StorePrivacyPolicyUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreProductSelectionsChanged", typeof(commercetools.Sdk.Api.Models.Messages.StoreProductSelectionsChangedMessagePayload))]
    [SubTypeDiscriminator("StoreRefundPolicyUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreRefundPolicyUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreShippingPolicyUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreShippingPolicyUrlSetMessagePayload))]
    [SubTypeDiscriminator("StoreSupplyChannelsChanged", typeof(commercetools.Sdk.Api.Models.Messages.StoreSupplyChannelsChangedMessagePayload))]
    [SubTypeDiscriminator("StoreTermsOfServiceUrlSet", typeof(commercetools.Sdk.Api.Models.Messages.StoreTermsOfServiceUrlSetMessagePayload))]
    [SubTypeDiscriminator("VariantCreated", typeof(commercetools.Sdk.Api.Models.Messages.VariantCreatedMessagePayload))]
    [SubTypeDiscriminator("VariantDeleted", typeof(commercetools.Sdk.Api.Models.Messages.VariantDeletedMessagePayload))]
    [SubTypeDiscriminator("VariantImageAdded", typeof(commercetools.Sdk.Api.Models.Messages.VariantImageAddedMessagePayload))]
    [SubTypeDiscriminator("VariantImagesSet", typeof(commercetools.Sdk.Api.Models.Messages.VariantImagesSetMessagePayload))]
    [SubTypeDiscriminator("VariantKeySet", typeof(commercetools.Sdk.Api.Models.Messages.VariantKeySetMessagePayload))]
    [SubTypeDiscriminator("VariantPublished", typeof(commercetools.Sdk.Api.Models.Messages.VariantPublishedMessagePayload))]
    [SubTypeDiscriminator("VariantSkuSet", typeof(commercetools.Sdk.Api.Models.Messages.VariantSkuSetMessagePayload))]
    [SubTypeDiscriminator("VariantStagedChangesRemoved", typeof(commercetools.Sdk.Api.Models.Messages.VariantStagedChangesRemovedMessagePayload))]
    [SubTypeDiscriminator("VariantUnpublished", typeof(commercetools.Sdk.Api.Models.Messages.VariantUnpublishedMessagePayload))]
    public partial interface IMessagePayload
    {
        string Type { get; set; }

        static commercetools.Sdk.Api.Models.Messages.ApprovalFlowApprovedMessagePayload ApprovalFlowApproved(Action<commercetools.Sdk.Api.Models.Messages.ApprovalFlowApprovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalFlowApprovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalFlowCompletedMessagePayload ApprovalFlowCompleted(Action<commercetools.Sdk.Api.Models.Messages.ApprovalFlowCompletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalFlowCompletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalFlowCreatedMessagePayload ApprovalFlowCreated(Action<commercetools.Sdk.Api.Models.Messages.ApprovalFlowCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalFlowCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalFlowRejectedMessagePayload ApprovalFlowRejected(Action<commercetools.Sdk.Api.Models.Messages.ApprovalFlowRejectedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalFlowRejectedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleApproversSetMessagePayload ApprovalRuleApproversSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleApproversSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleApproversSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleCreatedMessagePayload ApprovalRuleCreated(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleDescriptionSetMessagePayload ApprovalRuleDescriptionSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleDescriptionSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleDescriptionSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleKeySetMessagePayload ApprovalRuleKeySet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleNameSetMessagePayload ApprovalRuleNameSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRulePredicateSetMessagePayload ApprovalRulePredicateSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRulePredicateSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRulePredicateSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleRequestersSetMessagePayload ApprovalRuleRequestersSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleRequestersSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleRequestersSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ApprovalRuleStatusSetMessagePayload ApprovalRuleStatusSet(Action<commercetools.Sdk.Api.Models.Messages.ApprovalRuleStatusSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ApprovalRuleStatusSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRoleBuyerAssignableChangedMessagePayload AssociateRoleBuyerAssignableChanged(Action<commercetools.Sdk.Api.Models.Messages.AssociateRoleBuyerAssignableChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRoleBuyerAssignableChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRoleCreatedMessagePayload AssociateRoleCreated(Action<commercetools.Sdk.Api.Models.Messages.AssociateRoleCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRoleCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRoleDeletedMessagePayload AssociateRoleDeleted(Action<commercetools.Sdk.Api.Models.Messages.AssociateRoleDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRoleDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRoleNameSetMessagePayload AssociateRoleNameSet(Action<commercetools.Sdk.Api.Models.Messages.AssociateRoleNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRoleNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionAddedMessagePayload AssociateRolePermissionAdded(Action<commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionRemovedMessagePayload AssociateRolePermissionRemoved(Action<commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionsSetMessagePayload AssociateRolePermissionsSet(Action<commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionsSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.AssociateRolePermissionsSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressAddedMessagePayload BusinessUnitAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressChangedMessagePayload BusinessUnitAddressChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldAddedMessagePayload BusinessUnitAddressCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldChangedMessagePayload BusinessUnitAddressCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldRemovedMessagePayload BusinessUnitAddressCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeRemovedMessagePayload BusinessUnitAddressCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeSetMessagePayload BusinessUnitAddressCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressRemovedMessagePayload BusinessUnitAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitApprovalRuleModeChangedMessagePayload BusinessUnitApprovalRuleModeChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitApprovalRuleModeChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitApprovalRuleModeChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateAddedMessagePayload BusinessUnitAssociateAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateChangedMessagePayload BusinessUnitAssociateChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateModeChangedMessagePayload BusinessUnitAssociateModeChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateModeChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateModeChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateRemovedMessagePayload BusinessUnitAssociateRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociateRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociatesSetMessagePayload BusinessUnitAssociatesSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociatesSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitAssociatesSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressAddedMessagePayload BusinessUnitBillingAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressRemovedMessagePayload BusinessUnitBillingAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitBillingAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitContactEmailSetMessagePayload BusinessUnitContactEmailSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitContactEmailSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitContactEmailSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCreatedMessagePayload BusinessUnitCreated(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentAddedMessagePayload BusinessUnitCustomerGroupAssignmentAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessagePayload BusinessUnitCustomerGroupAssignmentRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentsSetMessagePayload BusinessUnitCustomerGroupAssignmentsSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentsSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomerGroupAssignmentsSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldAddedMessagePayload BusinessUnitCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldChangedMessagePayload BusinessUnitCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldRemovedMessagePayload BusinessUnitCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeRemovedMessagePayload BusinessUnitCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeSetMessagePayload BusinessUnitCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultBillingAddressSetMessagePayload BusinessUnitDefaultBillingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultBillingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultBillingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultShippingAddressSetMessagePayload BusinessUnitDefaultShippingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultShippingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitDefaultShippingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitDeletedMessagePayload BusinessUnitDeleted(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitNameChangedMessagePayload BusinessUnitNameChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitNameChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitNameChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitParentChangedMessagePayload BusinessUnitParentChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitParentChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitParentChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressAddedMessagePayload BusinessUnitShippingAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressRemovedMessagePayload BusinessUnitShippingAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitShippingAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitStatusChangedMessagePayload BusinessUnitStatusChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitStatusChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitStatusChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreAddedMessagePayload BusinessUnitStoreAdded(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreModeChangedMessagePayload BusinessUnitStoreModeChanged(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreModeChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreModeChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreRemovedMessagePayload BusinessUnitStoreRemoved(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitStoreRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitStoresSetMessagePayload BusinessUnitStoresSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitStoresSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitStoresSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitTopLevelUnitSetMessagePayload BusinessUnitTopLevelUnitSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitTopLevelUnitSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitTopLevelUnitSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.BusinessUnitTypeSetMessagePayload BusinessUnitTypeSet(Action<commercetools.Sdk.Api.Models.Messages.BusinessUnitTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.BusinessUnitTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartDiscountCreatedMessagePayload CartDiscountCreated(Action<commercetools.Sdk.Api.Models.Messages.CartDiscountCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartDiscountCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartDiscountDeletedMessagePayload CartDiscountDeleted(Action<commercetools.Sdk.Api.Models.Messages.CartDiscountDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartDiscountDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartDiscountStoreAddedMessagePayload CartDiscountStoreAdded(Action<commercetools.Sdk.Api.Models.Messages.CartDiscountStoreAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartDiscountStoreAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartDiscountStoreRemovedMessagePayload CartDiscountStoreRemoved(Action<commercetools.Sdk.Api.Models.Messages.CartDiscountStoreRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartDiscountStoreRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartDiscountStoresSetMessagePayload CartDiscountStoresSet(Action<commercetools.Sdk.Api.Models.Messages.CartDiscountStoresSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartDiscountStoresSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartEstimatedDeliverySetMessagePayload CartEstimatedDeliverySet(Action<commercetools.Sdk.Api.Models.Messages.CartEstimatedDeliverySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartEstimatedDeliverySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartFrozenMessagePayload CartFrozen(Action<commercetools.Sdk.Api.Models.Messages.CartFrozenMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartFrozenMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartLockedMessagePayload CartLocked(Action<commercetools.Sdk.Api.Models.Messages.CartLockedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartLockedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartPurchaseOrderNumberSetMessagePayload CartPurchaseOrderNumberSet(Action<commercetools.Sdk.Api.Models.Messages.CartPurchaseOrderNumberSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartPurchaseOrderNumberSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartUnfrozenMessagePayload CartUnfrozen(Action<commercetools.Sdk.Api.Models.Messages.CartUnfrozenMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartUnfrozenMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CartUnlockedMessagePayload CartUnlocked(Action<commercetools.Sdk.Api.Models.Messages.CartUnlockedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CartUnlockedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CategoryCreatedMessagePayload CategoryCreated(Action<commercetools.Sdk.Api.Models.Messages.CategoryCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CategoryCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CategorySlugChangedMessagePayload CategorySlugChanged(Action<commercetools.Sdk.Api.Models.Messages.CategorySlugChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CategorySlugChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressAddedMessagePayload CustomerAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressChangedMessagePayload CustomerAddressChanged(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldAddedMessagePayload CustomerAddressCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldChangedMessagePayload CustomerAddressCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldRemovedMessagePayload CustomerAddressCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeRemovedMessagePayload CustomerAddressCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeSetMessagePayload CustomerAddressCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerAddressRemovedMessagePayload CustomerAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressAddedMessagePayload CustomerBillingAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressRemovedMessagePayload CustomerBillingAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerBillingAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCompanyNameSetMessagePayload CustomerCompanyNameSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerCompanyNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCompanyNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCreatedMessagePayload CustomerCreated(Action<commercetools.Sdk.Api.Models.Messages.CustomerCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldAddedMessagePayload CustomerCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldChangedMessagePayload CustomerCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldRemovedMessagePayload CustomerCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeRemovedMessagePayload CustomerCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeSetMessagePayload CustomerCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerDateOfBirthSetMessagePayload CustomerDateOfBirthSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerDateOfBirthSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerDateOfBirthSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerDefaultBillingAddressSetMessagePayload CustomerDefaultBillingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerDefaultBillingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerDefaultBillingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerDefaultShippingAddressSetMessagePayload CustomerDefaultShippingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerDefaultShippingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerDefaultShippingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerDeletedMessagePayload CustomerDeleted(Action<commercetools.Sdk.Api.Models.Messages.CustomerDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerEmailChangedMessagePayload CustomerEmailChanged(Action<commercetools.Sdk.Api.Models.Messages.CustomerEmailChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerEmailChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerEmailTokenCreatedMessagePayload CustomerEmailTokenCreated(Action<commercetools.Sdk.Api.Models.Messages.CustomerEmailTokenCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerEmailTokenCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerEmailVerifiedMessagePayload CustomerEmailVerified(Action<commercetools.Sdk.Api.Models.Messages.CustomerEmailVerifiedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerEmailVerifiedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerExternalIdSetMessagePayload CustomerExternalIdSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerExternalIdSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerExternalIdSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerFirstNameSetMessagePayload CustomerFirstNameSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerFirstNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerFirstNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentAddedMessagePayload CustomerGroupAssignmentAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentRemovedMessagePayload CustomerGroupAssignmentRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentsSetMessagePayload CustomerGroupAssignmentsSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentsSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupAssignmentsSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldAddedMessagePayload CustomerGroupCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldChangedMessagePayload CustomerGroupCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldRemovedMessagePayload CustomerGroupCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeRemovedMessagePayload CustomerGroupCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeSetMessagePayload CustomerGroupCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerGroupSetMessagePayload CustomerGroupSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerGroupSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerGroupSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerLastNameSetMessagePayload CustomerLastNameSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerLastNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerLastNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerPasswordTokenCreatedMessagePayload CustomerPasswordTokenCreated(Action<commercetools.Sdk.Api.Models.Messages.CustomerPasswordTokenCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerPasswordTokenCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerPasswordUpdatedMessagePayload CustomerPasswordUpdated(Action<commercetools.Sdk.Api.Models.Messages.CustomerPasswordUpdatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerPasswordUpdatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressAddedMessagePayload CustomerShippingAddressAdded(Action<commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressRemovedMessagePayload CustomerShippingAddressRemoved(Action<commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerShippingAddressRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerStoresSetMessagePayload CustomerStoresSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerStoresSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerStoresSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomerTitleSetMessagePayload CustomerTitleSet(Action<commercetools.Sdk.Api.Models.Messages.CustomerTitleSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomerTitleSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.CustomLineItemStateTransitionMessagePayload CustomLineItemStateTransition(Action<commercetools.Sdk.Api.Models.Messages.CustomLineItemStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.CustomLineItemStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryAddedMessagePayload DeliveryAdded(Action<commercetools.Sdk.Api.Models.Messages.DeliveryAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryAddressSetMessagePayload DeliveryAddressSet(Action<commercetools.Sdk.Api.Models.Messages.DeliveryAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldAddedMessagePayload DeliveryCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldChangedMessagePayload DeliveryCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldRemovedMessagePayload DeliveryCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeRemovedMessagePayload DeliveryCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeSetMessagePayload DeliveryCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryItemsUpdatedMessagePayload DeliveryItemsUpdated(Action<commercetools.Sdk.Api.Models.Messages.DeliveryItemsUpdatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryItemsUpdatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DeliveryRemovedMessagePayload DeliveryRemoved(Action<commercetools.Sdk.Api.Models.Messages.DeliveryRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DeliveryRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountCodeCreatedMessagePayload DiscountCodeCreated(Action<commercetools.Sdk.Api.Models.Messages.DiscountCodeCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountCodeCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountCodeDeletedMessagePayload DiscountCodeDeleted(Action<commercetools.Sdk.Api.Models.Messages.DiscountCodeDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountCodeDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountCodeKeySetMessagePayload DiscountCodeKeySet(Action<commercetools.Sdk.Api.Models.Messages.DiscountCodeKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountCodeKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountGroupCreatedMessagePayload DiscountGroupCreated(Action<commercetools.Sdk.Api.Models.Messages.DiscountGroupCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountGroupCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountGroupDeletedMessagePayload DiscountGroupDeleted(Action<commercetools.Sdk.Api.Models.Messages.DiscountGroupDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountGroupDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountGroupIsActiveSetMessagePayload DiscountGroupIsActiveSet(Action<commercetools.Sdk.Api.Models.Messages.DiscountGroupIsActiveSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountGroupIsActiveSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountGroupKeySetMessagePayload DiscountGroupKeySet(Action<commercetools.Sdk.Api.Models.Messages.DiscountGroupKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountGroupKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.DiscountGroupSortOrderSetMessagePayload DiscountGroupSortOrderSet(Action<commercetools.Sdk.Api.Models.Messages.DiscountGroupSortOrderSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.DiscountGroupSortOrderSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryCreatedMessagePayload InventoryEntryCreated(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryDeletedMessagePayload InventoryEntryDeleted(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryOutOfStockMessagePayload InventoryEntryOutOfStock(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryOutOfStockMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryOutOfStockMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryQuantitySetMessagePayload InventoryEntryQuantitySet(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryQuantitySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryQuantitySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryReorderPointMessagePayload InventoryEntryReorderPoint(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryReorderPointMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryReorderPointMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntryReservationExpirationInMinutesSetMessagePayload InventoryEntryReservationExpirationInMinutesSet(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntryReservationExpirationInMinutesSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntryReservationExpirationInMinutesSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.InventoryEntrySafetyStockMessagePayload InventoryEntrySafetyStock(Action<commercetools.Sdk.Api.Models.Messages.InventoryEntrySafetyStockMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.InventoryEntrySafetyStockMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.LineItemStateTransitionMessagePayload LineItemStateTransition(Action<commercetools.Sdk.Api.Models.Messages.LineItemStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.LineItemStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderBillingAddressSetMessagePayload OrderBillingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.OrderBillingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderBillingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderBusinessUnitSetMessagePayload OrderBusinessUnitSet(Action<commercetools.Sdk.Api.Models.Messages.OrderBusinessUnitSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderBusinessUnitSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCreatedMessagePayload OrderCreated(Action<commercetools.Sdk.Api.Models.Messages.OrderCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCreatedFromRecurringOrderMessagePayload OrderCreatedFromRecurringOrder(Action<commercetools.Sdk.Api.Models.Messages.OrderCreatedFromRecurringOrderMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCreatedFromRecurringOrderMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomerEmailSetMessagePayload OrderCustomerEmailSet(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomerEmailSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomerEmailSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomerGroupSetMessagePayload OrderCustomerGroupSet(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomerGroupSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomerGroupSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomerSetMessagePayload OrderCustomerSet(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomerSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomerSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomFieldAddedMessagePayload OrderCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomFieldChangedMessagePayload OrderCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomFieldRemovedMessagePayload OrderCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemAddedMessagePayload OrderCustomLineItemAdded(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemDiscountSetMessagePayload OrderCustomLineItemDiscountSet(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemDiscountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemDiscountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemQuantityChangedMessagePayload OrderCustomLineItemQuantityChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemQuantityChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemQuantityChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemRemovedMessagePayload OrderCustomLineItemRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomLineItemRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomTypeRemovedMessagePayload OrderCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderCustomTypeSetMessagePayload OrderCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.OrderCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderDeletedMessagePayload OrderDeleted(Action<commercetools.Sdk.Api.Models.Messages.OrderDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeAddedMessagePayload OrderDiscountCodeAdded(Action<commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeRemovedMessagePayload OrderDiscountCodeRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeStateSetMessagePayload OrderDiscountCodeStateSet(Action<commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeStateSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderDiscountCodeStateSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderEditAppliedMessagePayload OrderEditApplied(Action<commercetools.Sdk.Api.Models.Messages.OrderEditAppliedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderEditAppliedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderEstimatedDeliverySetMessagePayload OrderEstimatedDeliverySet(Action<commercetools.Sdk.Api.Models.Messages.OrderEstimatedDeliverySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderEstimatedDeliverySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderImportedMessagePayload OrderImported(Action<commercetools.Sdk.Api.Models.Messages.OrderImportedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderImportedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderLineItemAddedMessagePayload OrderLineItemAdded(Action<commercetools.Sdk.Api.Models.Messages.OrderLineItemAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderLineItemAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderLineItemDiscountSetMessagePayload OrderLineItemDiscountSet(Action<commercetools.Sdk.Api.Models.Messages.OrderLineItemDiscountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderLineItemDiscountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderLineItemDistributionChannelSetMessagePayload OrderLineItemDistributionChannelSet(Action<commercetools.Sdk.Api.Models.Messages.OrderLineItemDistributionChannelSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderLineItemDistributionChannelSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderLineItemRemovedMessagePayload OrderLineItemRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderLineItemRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderLineItemRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderPaymentAddedMessagePayload OrderPaymentAdded(Action<commercetools.Sdk.Api.Models.Messages.OrderPaymentAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderPaymentAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderPaymentRemovedMessagePayload OrderPaymentRemoved(Action<commercetools.Sdk.Api.Models.Messages.OrderPaymentRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderPaymentRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderPaymentStateChangedMessagePayload OrderPaymentStateChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderPaymentStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderPaymentStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderPurchaseOrderNumberSetMessagePayload OrderPurchaseOrderNumberSet(Action<commercetools.Sdk.Api.Models.Messages.OrderPurchaseOrderNumberSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderPurchaseOrderNumberSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderReturnShipmentStateChangedMessagePayload OrderReturnShipmentStateChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderReturnShipmentStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderReturnShipmentStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderShipmentStateChangedMessagePayload OrderShipmentStateChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderShipmentStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderShipmentStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderShippingAddressSetMessagePayload OrderShippingAddressSet(Action<commercetools.Sdk.Api.Models.Messages.OrderShippingAddressSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderShippingAddressSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderShippingInfoSetMessagePayload OrderShippingInfoSet(Action<commercetools.Sdk.Api.Models.Messages.OrderShippingInfoSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderShippingInfoSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderShippingRateInputSetMessagePayload OrderShippingRateInputSet(Action<commercetools.Sdk.Api.Models.Messages.OrderShippingRateInputSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderShippingRateInputSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderStateChangedMessagePayload OrderStateChanged(Action<commercetools.Sdk.Api.Models.Messages.OrderStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderStateTransitionMessagePayload OrderStateTransition(Action<commercetools.Sdk.Api.Models.Messages.OrderStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.OrderStoreSetMessagePayload OrderStoreSet(Action<commercetools.Sdk.Api.Models.Messages.OrderStoreSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.OrderStoreSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ParcelAddedToDeliveryMessagePayload ParcelAddedToDelivery(Action<commercetools.Sdk.Api.Models.Messages.ParcelAddedToDeliveryMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ParcelAddedToDeliveryMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ParcelItemsUpdatedMessagePayload ParcelItemsUpdated(Action<commercetools.Sdk.Api.Models.Messages.ParcelItemsUpdatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ParcelItemsUpdatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ParcelMeasurementsUpdatedMessagePayload ParcelMeasurementsUpdated(Action<commercetools.Sdk.Api.Models.Messages.ParcelMeasurementsUpdatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ParcelMeasurementsUpdatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ParcelRemovedFromDeliveryMessagePayload ParcelRemovedFromDelivery(Action<commercetools.Sdk.Api.Models.Messages.ParcelRemovedFromDeliveryMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ParcelRemovedFromDeliveryMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ParcelTrackingDataUpdatedMessagePayload ParcelTrackingDataUpdated(Action<commercetools.Sdk.Api.Models.Messages.ParcelTrackingDataUpdatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ParcelTrackingDataUpdatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentCreatedMessagePayload PaymentCreated(Action<commercetools.Sdk.Api.Models.Messages.PaymentCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentInteractionAddedMessagePayload PaymentInteractionAdded(Action<commercetools.Sdk.Api.Models.Messages.PaymentInteractionAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentInteractionAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentInterfaceIdSetMessagePayload PaymentInterfaceIdSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentInterfaceIdSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentInterfaceIdSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCreatedMessagePayload PaymentMethodCreated(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldAddedMessagePayload PaymentMethodCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldChangedMessagePayload PaymentMethodCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldRemovedMessagePayload PaymentMethodCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeRemovedMessagePayload PaymentMethodCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeSetMessagePayload PaymentMethodCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodDefaultSetMessagePayload PaymentMethodDefaultSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodDefaultSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodDefaultSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodDeletedMessagePayload PaymentMethodDeleted(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldAddedMessagePayload PaymentMethodInfoCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldChangedMessagePayload PaymentMethodInfoCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldRemovedMessagePayload PaymentMethodInfoCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeRemovedMessagePayload PaymentMethodInfoCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeSetMessagePayload PaymentMethodInfoCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceAccountSetMessagePayload PaymentMethodInfoInterfaceAccountSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceAccountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceAccountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceSetMessagePayload PaymentMethodInfoInterfaceSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoInterfaceSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoMethodSetMessagePayload PaymentMethodInfoMethodSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoMethodSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoMethodSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoNameSetMessagePayload PaymentMethodInfoNameSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoTokenSetMessagePayload PaymentMethodInfoTokenSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoTokenSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInfoTokenSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodInterfaceAccountSetMessagePayload PaymentMethodInterfaceAccountSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodInterfaceAccountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodInterfaceAccountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodKeySetMessagePayload PaymentMethodKeySet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodMethodSetMessagePayload PaymentMethodMethodSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodMethodSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodMethodSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodNameSetMessagePayload PaymentMethodNameSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentInterfaceSetMessagePayload PaymentMethodPaymentInterfaceSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentInterfaceSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentInterfaceSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentMethodStatusSetMessagePayload PaymentMethodPaymentMethodStatusSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentMethodStatusSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentMethodPaymentMethodStatusSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentStatusInterfaceCodeSetMessagePayload PaymentStatusInterfaceCodeSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentStatusInterfaceCodeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentStatusInterfaceCodeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentStatusStateTransitionMessagePayload PaymentStatusStateTransition(Action<commercetools.Sdk.Api.Models.Messages.PaymentStatusStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentStatusStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentTransactionAddedMessagePayload PaymentTransactionAdded(Action<commercetools.Sdk.Api.Models.Messages.PaymentTransactionAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentTransactionAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentTransactionInterfaceIdSetMessagePayload PaymentTransactionInterfaceIdSet(Action<commercetools.Sdk.Api.Models.Messages.PaymentTransactionInterfaceIdSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentTransactionInterfaceIdSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.PaymentTransactionStateChangedMessagePayload PaymentTransactionStateChanged(Action<commercetools.Sdk.Api.Models.Messages.PaymentTransactionStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.PaymentTransactionStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductAddedToCategoryMessagePayload ProductAddedToCategory(Action<commercetools.Sdk.Api.Models.Messages.ProductAddedToCategoryMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductAddedToCategoryMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductCreatedMessagePayload ProductCreated(Action<commercetools.Sdk.Api.Models.Messages.ProductCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductDeletedMessagePayload ProductDeleted(Action<commercetools.Sdk.Api.Models.Messages.ProductDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductImageAddedMessagePayload ProductImageAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductImageAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductImageAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceAddedMessagePayload ProductPriceAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceChangedMessagePayload ProductPriceChanged(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldAddedMessagePayload ProductPriceCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldChangedMessagePayload ProductPriceCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldRemovedMessagePayload ProductPriceCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsRemovedMessagePayload ProductPriceCustomFieldsRemoved(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsSetMessagePayload ProductPriceCustomFieldsSet(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceCustomFieldsSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceDiscountsSetMessagePayload ProductPriceDiscountsSet(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceDiscountsSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceDiscountsSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceExternalDiscountSetMessagePayload ProductPriceExternalDiscountSet(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceExternalDiscountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceExternalDiscountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceKeySetMessagePayload ProductPriceKeySet(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceModeSetMessagePayload ProductPriceModeSet(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceModeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceModeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPriceRemovedMessagePayload ProductPriceRemoved(Action<commercetools.Sdk.Api.Models.Messages.ProductPriceRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPriceRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPricesSetMessagePayload ProductPricesSet(Action<commercetools.Sdk.Api.Models.Messages.ProductPricesSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPricesSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductPublishedMessagePayload ProductPublished(Action<commercetools.Sdk.Api.Models.Messages.ProductPublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductPublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductRemovedFromCategoryMessagePayload ProductRemovedFromCategory(Action<commercetools.Sdk.Api.Models.Messages.ProductRemovedFromCategoryMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductRemovedFromCategoryMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductRevertedStagedChangesMessagePayload ProductRevertedStagedChanges(Action<commercetools.Sdk.Api.Models.Messages.ProductRevertedStagedChangesMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductRevertedStagedChangesMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionCreatedMessagePayload ProductSelectionCreated(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionDeletedMessagePayload ProductSelectionDeleted(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionProductAddedMessagePayload ProductSelectionProductAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionProductAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionProductAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionProductExcludedMessagePayload ProductSelectionProductExcluded(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionProductExcludedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionProductExcludedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionProductRemovedMessagePayload ProductSelectionProductRemoved(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionProductRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionProductRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantExclusionChangedMessagePayload ProductSelectionVariantExclusionChanged(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantExclusionChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantExclusionChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantSelectionChangedMessagePayload ProductSelectionVariantSelectionChanged(Action<commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantSelectionChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSelectionVariantSelectionChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductSlugChangedMessagePayload ProductSlugChanged(Action<commercetools.Sdk.Api.Models.Messages.ProductSlugChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductSlugChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductStateTransitionMessagePayload ProductStateTransition(Action<commercetools.Sdk.Api.Models.Messages.ProductStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringCreatedMessagePayload ProductTailoringCreated(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringDeletedMessagePayload ProductTailoringDeleted(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringDescriptionSetMessagePayload ProductTailoringDescriptionSet(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringDescriptionSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringDescriptionSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringImageAddedMessagePayload ProductTailoringImageAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringImageAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringImageAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringImagesSetMessagePayload ProductTailoringImagesSet(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringImagesSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringImagesSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringKeySetMessagePayload ProductTailoringKeySet(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringNameSetMessagePayload ProductTailoringNameSet(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringPublishedMessagePayload ProductTailoringPublished(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringPublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringPublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringSlugSetMessagePayload ProductTailoringSlugSet(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringSlugSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringSlugSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductTailoringUnpublishedMessagePayload ProductTailoringUnpublished(Action<commercetools.Sdk.Api.Models.Messages.ProductTailoringUnpublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductTailoringUnpublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductUnpublishedMessagePayload ProductUnpublished(Action<commercetools.Sdk.Api.Models.Messages.ProductUnpublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductUnpublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductVariantAddedMessagePayload ProductVariantAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductVariantAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductVariantAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductVariantDeletedMessagePayload ProductVariantDeleted(Action<commercetools.Sdk.Api.Models.Messages.ProductVariantDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductVariantDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringAddedMessagePayload ProductVariantTailoringAdded(Action<commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringRemovedMessagePayload ProductVariantTailoringRemoved(Action<commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ProductVariantTailoringRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteCreatedMessagePayload QuoteCreated(Action<commercetools.Sdk.Api.Models.Messages.QuoteCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteCustomerChangedMessagePayload QuoteCustomerChanged(Action<commercetools.Sdk.Api.Models.Messages.QuoteCustomerChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteCustomerChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteDeletedMessagePayload QuoteDeleted(Action<commercetools.Sdk.Api.Models.Messages.QuoteDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRenegotiationRequestedMessagePayload QuoteRenegotiationRequested(Action<commercetools.Sdk.Api.Models.Messages.QuoteRenegotiationRequestedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRenegotiationRequestedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRequestCreatedMessagePayload QuoteRequestCreated(Action<commercetools.Sdk.Api.Models.Messages.QuoteRequestCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRequestCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRequestCustomerChangedMessagePayload QuoteRequestCustomerChanged(Action<commercetools.Sdk.Api.Models.Messages.QuoteRequestCustomerChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRequestCustomerChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRequestDeletedMessagePayload QuoteRequestDeleted(Action<commercetools.Sdk.Api.Models.Messages.QuoteRequestDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRequestDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRequestStateChangedMessagePayload QuoteRequestStateChanged(Action<commercetools.Sdk.Api.Models.Messages.QuoteRequestStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRequestStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteRequestStateTransitionMessagePayload QuoteRequestStateTransition(Action<commercetools.Sdk.Api.Models.Messages.QuoteRequestStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteRequestStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteStateChangedMessagePayload QuoteStateChanged(Action<commercetools.Sdk.Api.Models.Messages.QuoteStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.QuoteStateTransitionMessagePayload QuoteStateTransition(Action<commercetools.Sdk.Api.Models.Messages.QuoteStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.QuoteStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCreatedMessagePayload RecurringOrderCreated(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldAddedMessagePayload RecurringOrderCustomFieldAdded(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldChangedMessagePayload RecurringOrderCustomFieldChanged(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldRemovedMessagePayload RecurringOrderCustomFieldRemoved(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomFieldRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeRemovedMessagePayload RecurringOrderCustomTypeRemoved(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeSetMessagePayload RecurringOrderCustomTypeSet(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderCustomTypeSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderDeletedMessagePayload RecurringOrderDeleted(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderExpiresAtSetMessagePayload RecurringOrderExpiresAtSet(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderExpiresAtSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderExpiresAtSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderFailedMessagePayload RecurringOrderFailed(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderFailedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderFailedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderKeySetMessagePayload RecurringOrderKeySet(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderNowRequestedMessagePayload RecurringOrderNowRequested(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderNowRequestedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderNowRequestedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderScheduleSetMessagePayload RecurringOrderScheduleSet(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderScheduleSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderScheduleSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderStartsAtSetMessagePayload RecurringOrderStartsAtSet(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderStartsAtSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderStartsAtSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderStateChangedMessagePayload RecurringOrderStateChanged(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.RecurringOrderStateTransitionMessagePayload RecurringOrderStateTransition(Action<commercetools.Sdk.Api.Models.Messages.RecurringOrderStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.RecurringOrderStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ReturnInfoAddedMessagePayload ReturnInfoAdded(Action<commercetools.Sdk.Api.Models.Messages.ReturnInfoAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ReturnInfoAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ReturnInfoSetMessagePayload ReturnInfoSet(Action<commercetools.Sdk.Api.Models.Messages.ReturnInfoSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ReturnInfoSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ReviewCreatedMessagePayload ReviewCreated(Action<commercetools.Sdk.Api.Models.Messages.ReviewCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ReviewCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ReviewRatingSetMessagePayload ReviewRatingSet(Action<commercetools.Sdk.Api.Models.Messages.ReviewRatingSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ReviewRatingSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ReviewStateTransitionMessagePayload ReviewStateTransition(Action<commercetools.Sdk.Api.Models.Messages.ReviewStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ReviewStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemAddedMessagePayload ShoppingListLineItemAdded(Action<commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemRemovedMessagePayload ShoppingListLineItemRemoved(Action<commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ShoppingListLineItemRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.ShoppingListStoreSetMessagePayload ShoppingListStoreSet(Action<commercetools.Sdk.Api.Models.Messages.ShoppingListStoreSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.ShoppingListStoreSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteCreatedMessagePayload StagedQuoteCreated(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteDeletedMessagePayload StagedQuoteDeleted(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteSellerCommentSetMessagePayload StagedQuoteSellerCommentSet(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteSellerCommentSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteSellerCommentSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteStateChangedMessagePayload StagedQuoteStateChanged(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteStateChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteStateChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteStateTransitionMessagePayload StagedQuoteStateTransition(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteStateTransitionMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteStateTransitionMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StagedQuoteValidToSetMessagePayload StagedQuoteValidToSet(Action<commercetools.Sdk.Api.Models.Messages.StagedQuoteValidToSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StagedQuoteValidToSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceActiveChangedMessagePayload StandalonePriceActiveChanged(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceActiveChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceActiveChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceCreatedMessagePayload StandalonePriceCreated(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceDeletedMessagePayload StandalonePriceDeleted(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceDiscountSetMessagePayload StandalonePriceDiscountSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceDiscountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceDiscountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceExternalDiscountSetMessagePayload StandalonePriceExternalDiscountSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceExternalDiscountSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceExternalDiscountSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceKeySetMessagePayload StandalonePriceKeySet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesAppliedMessagePayload StandalonePriceStagedChangesApplied(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesAppliedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesAppliedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesRemovedMessagePayload StandalonePriceStagedChangesRemoved(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceStagedChangesRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceTaxBasisSetMessagePayload StandalonePriceTaxBasisSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceTaxBasisSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceTaxBasisSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceTierAddedMessagePayload StandalonePriceTierAdded(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceTierAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceTierAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceTierRemovedMessagePayload StandalonePriceTierRemoved(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceTierRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceTierRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceTiersSetMessagePayload StandalonePriceTiersSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceTiersSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceTiersSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromAndUntilSetMessagePayload StandalonePriceValidFromAndUntilSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromAndUntilSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromAndUntilSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromSetMessagePayload StandalonePriceValidFromSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceValidFromSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceValidUntilSetMessagePayload StandalonePriceValidUntilSet(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceValidUntilSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceValidUntilSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StandalonePriceValueChangedMessagePayload StandalonePriceValueChanged(Action<commercetools.Sdk.Api.Models.Messages.StandalonePriceValueChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StandalonePriceValueChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreCheckoutUrlTemplateSetMessagePayload StoreCheckoutUrlTemplateSet(Action<commercetools.Sdk.Api.Models.Messages.StoreCheckoutUrlTemplateSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreCheckoutUrlTemplateSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreContactUrlSetMessagePayload StoreContactUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreContactUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreContactUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreCookiePolicyUrlSetMessagePayload StoreCookiePolicyUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreCookiePolicyUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreCookiePolicyUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreCountriesChangedMessagePayload StoreCountriesChanged(Action<commercetools.Sdk.Api.Models.Messages.StoreCountriesChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreCountriesChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreCreatedMessagePayload StoreCreated(Action<commercetools.Sdk.Api.Models.Messages.StoreCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreDeletedMessagePayload StoreDeleted(Action<commercetools.Sdk.Api.Models.Messages.StoreDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreDistributionChannelsChangedMessagePayload StoreDistributionChannelsChanged(Action<commercetools.Sdk.Api.Models.Messages.StoreDistributionChannelsChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreDistributionChannelsChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreFaqUrlSetMessagePayload StoreFaqUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreFaqUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreFaqUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreImprintUrlSetMessagePayload StoreImprintUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreImprintUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreImprintUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreLanguagesChangedMessagePayload StoreLanguagesChanged(Action<commercetools.Sdk.Api.Models.Messages.StoreLanguagesChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreLanguagesChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreNameSetMessagePayload StoreNameSet(Action<commercetools.Sdk.Api.Models.Messages.StoreNameSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreNameSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreOrderUrlTemplateSetMessagePayload StoreOrderUrlTemplateSet(Action<commercetools.Sdk.Api.Models.Messages.StoreOrderUrlTemplateSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreOrderUrlTemplateSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StorePrivacyPolicyUrlSetMessagePayload StorePrivacyPolicyUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StorePrivacyPolicyUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StorePrivacyPolicyUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreProductSelectionsChangedMessagePayload StoreProductSelectionsChanged(Action<commercetools.Sdk.Api.Models.Messages.StoreProductSelectionsChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreProductSelectionsChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreRefundPolicyUrlSetMessagePayload StoreRefundPolicyUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreRefundPolicyUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreRefundPolicyUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreShippingPolicyUrlSetMessagePayload StoreShippingPolicyUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreShippingPolicyUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreShippingPolicyUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreSupplyChannelsChangedMessagePayload StoreSupplyChannelsChanged(Action<commercetools.Sdk.Api.Models.Messages.StoreSupplyChannelsChangedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreSupplyChannelsChangedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.StoreTermsOfServiceUrlSetMessagePayload StoreTermsOfServiceUrlSet(Action<commercetools.Sdk.Api.Models.Messages.StoreTermsOfServiceUrlSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.StoreTermsOfServiceUrlSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantCreatedMessagePayload VariantCreated(Action<commercetools.Sdk.Api.Models.Messages.VariantCreatedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantCreatedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantDeletedMessagePayload VariantDeleted(Action<commercetools.Sdk.Api.Models.Messages.VariantDeletedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantDeletedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantImageAddedMessagePayload VariantImageAdded(Action<commercetools.Sdk.Api.Models.Messages.VariantImageAddedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantImageAddedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantImagesSetMessagePayload VariantImagesSet(Action<commercetools.Sdk.Api.Models.Messages.VariantImagesSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantImagesSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantKeySetMessagePayload VariantKeySet(Action<commercetools.Sdk.Api.Models.Messages.VariantKeySetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantKeySetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantPublishedMessagePayload VariantPublished(Action<commercetools.Sdk.Api.Models.Messages.VariantPublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantPublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantSkuSetMessagePayload VariantSkuSet(Action<commercetools.Sdk.Api.Models.Messages.VariantSkuSetMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantSkuSetMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantStagedChangesRemovedMessagePayload VariantStagedChangesRemoved(Action<commercetools.Sdk.Api.Models.Messages.VariantStagedChangesRemovedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantStagedChangesRemovedMessagePayload();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Messages.VariantUnpublishedMessagePayload VariantUnpublished(Action<commercetools.Sdk.Api.Models.Messages.VariantUnpublishedMessagePayload> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Messages.VariantUnpublishedMessagePayload();
            init?.Invoke(t);
            return t;
        }
    }
}
