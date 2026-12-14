using System;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Errors
{
    [TypeDiscriminator(nameof(Code))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.Errors.GraphQLErrorObject))]
    [SubTypeDiscriminator("AnonymousIdAlreadyInUse", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLAnonymousIdAlreadyInUseError))]
    [SubTypeDiscriminator("AssociateMissingPermission", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLAssociateMissingPermissionError))]
    [SubTypeDiscriminator("AttributeDefinitionAlreadyExists", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionAlreadyExistsError))]
    [SubTypeDiscriminator("AttributeDefinitionTypeConflict", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionTypeConflictError))]
    [SubTypeDiscriminator("AttributeNameDoesNotExist", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLAttributeNameDoesNotExistError))]
    [SubTypeDiscriminator("BadGateway", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLBadGatewayError))]
    [SubTypeDiscriminator("BulkOperationMaxItemsExceeded", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLBulkOperationMaxItemsExceededError))]
    [SubTypeDiscriminator("BusinessUnitAmbiguous", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitAmbiguousError))]
    [SubTypeDiscriminator("BusinessUnitLimitExceeded", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitLimitExceededError))]
    [SubTypeDiscriminator("BusinessUnitUnresolved", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitUnresolvedError))]
    [SubTypeDiscriminator("ConcurrentModification", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLConcurrentModificationError))]
    [SubTypeDiscriminator("ContentTooLarge", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLContentTooLargeError))]
    [SubTypeDiscriminator("CountryNotConfiguredInStore", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLCountryNotConfiguredInStoreError))]
    [SubTypeDiscriminator("DiscountCodeNonApplicable", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDiscountCodeNonApplicableError))]
    [SubTypeDiscriminator("DuplicateAttributeValue", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValueError))]
    [SubTypeDiscriminator("DuplicateAttributeValues", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValuesError))]
    [SubTypeDiscriminator("DuplicateEnumValues", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateEnumValuesError))]
    [SubTypeDiscriminator("DuplicateField", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldError))]
    [SubTypeDiscriminator("DuplicateFieldWithConflictingResource", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldWithConflictingResourceError))]
    [SubTypeDiscriminator("DuplicatePriceKey", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceKeyError))]
    [SubTypeDiscriminator("DuplicatePriceScope", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceScopeError))]
    [SubTypeDiscriminator("DuplicateStandalonePriceScope", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateStandalonePriceScopeError))]
    [SubTypeDiscriminator("DuplicateVariantValues", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateVariantValuesError))]
    [SubTypeDiscriminator("EditPreviewFailed", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLEditPreviewFailedError))]
    [SubTypeDiscriminator("EnumKeyAlreadyExists", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyAlreadyExistsError))]
    [SubTypeDiscriminator("EnumKeyDoesNotExist", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyDoesNotExistError))]
    [SubTypeDiscriminator("EnumValueIsUsed", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLEnumValueIsUsedError))]
    [SubTypeDiscriminator("EnumValuesMustMatch", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLEnumValuesMustMatchError))]
    [SubTypeDiscriminator("ExactLockConflict", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExactLockConflictError))]
    [SubTypeDiscriminator("ExpiredCustomerEmailToken", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerEmailTokenError))]
    [SubTypeDiscriminator("ExpiredCustomerPasswordToken", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerPasswordTokenError))]
    [SubTypeDiscriminator("ExtensionBadResponse", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionBadResponseError))]
    [SubTypeDiscriminator("ExtensionChainTooDeep", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooDeepError))]
    [SubTypeDiscriminator("ExtensionChainTooWide", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooWideError))]
    [SubTypeDiscriminator("ExtensionCircularDependency", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionCircularDependencyError))]
    [SubTypeDiscriminator("ExtensionDependencyExists", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionDependencyExistsError))]
    [SubTypeDiscriminator("ExtensionNoResponse", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionNoResponseError))]
    [SubTypeDiscriminator("ExtensionPredicateEvaluationFailed", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionPredicateEvaluationFailedError))]
    [SubTypeDiscriminator("ExtensionUpdateActionsFailed", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExtensionUpdateActionsFailedError))]
    [SubTypeDiscriminator("ExternalOAuthFailed", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLExternalOAuthFailedError))]
    [SubTypeDiscriminator("ExtractionFailed", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentExtractionFailedError))]
    [SubTypeDiscriminator("FeatureDisabled", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentFeatureDisabledError))]
    [SubTypeDiscriminator("FeatureRemoved", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLFeatureRemovedError))]
    [SubTypeDiscriminator("General", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLGeneralError))]
    [SubTypeDiscriminator("insufficient_scope", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInsufficientScopeError))]
    [SubTypeDiscriminator("InternalConstraintViolated", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInternalConstraintViolatedError))]
    [SubTypeDiscriminator("invalid_token", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidTokenError))]
    [SubTypeDiscriminator("InvalidCredentials", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCredentialsError))]
    [SubTypeDiscriminator("InvalidCurrentPassword", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCurrentPasswordError))]
    [SubTypeDiscriminator("InvalidField", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidFieldError))]
    [SubTypeDiscriminator("InvalidInput", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidInputError))]
    [SubTypeDiscriminator("InvalidItemShippingDetails", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidItemShippingDetailsError))]
    [SubTypeDiscriminator("InvalidJsonInput", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidJsonInputError))]
    [SubTypeDiscriminator("InvalidOperation", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidOperationError))]
    [SubTypeDiscriminator("InvalidSubject", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLInvalidSubjectError))]
    [SubTypeDiscriminator("LanguageNotConfigured", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLLanguageNotConfiguredError))]
    [SubTypeDiscriminator("LanguageUsedInStores", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLLanguageUsedInStoresError))]
    [SubTypeDiscriminator("LineItemQuantityAboveLimit", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityAboveLimitError))]
    [SubTypeDiscriminator("LineItemQuantityBelowLimit", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityBelowLimitError))]
    [SubTypeDiscriminator("LockedField", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLLockedFieldError))]
    [SubTypeDiscriminator("MatchingPriceNotFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMatchingPriceNotFoundError))]
    [SubTypeDiscriminator("MaxCartDiscountsReached", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMaxCartDiscountsReachedError))]
    [SubTypeDiscriminator("MaxDiscountGroupsReached", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMaxDiscountGroupsReachedError))]
    [SubTypeDiscriminator("MaxResourceLimitExceeded", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMaxResourceLimitExceededError))]
    [SubTypeDiscriminator("MaxStoreReferencesReached", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMaxStoreReferencesReachedError))]
    [SubTypeDiscriminator("MissingCountry", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCountryError))]
    [SubTypeDiscriminator("MissingCurrency", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCurrencyError))]
    [SubTypeDiscriminator("MissingCustomerEmail", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCustomerEmailError))]
    [SubTypeDiscriminator("MissingEntityType", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingEntityTypeError))]
    [SubTypeDiscriminator("MissingRoleOnChannel", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMissingRoleOnChannelError))]
    [SubTypeDiscriminator("MissingShoppingListName", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingShoppingListNameError))]
    [SubTypeDiscriminator("MissingTaxRateForCountry", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMissingTaxRateForCountryError))]
    [SubTypeDiscriminator("MoneyOverflow", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLMoneyOverflowError))]
    [SubTypeDiscriminator("NoLineItemsExtracted", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentNoLineItemsExtractedError))]
    [SubTypeDiscriminator("NoMatchingProductDiscountFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLNoMatchingProductDiscountFoundError))]
    [SubTypeDiscriminator("ObjectNotFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLObjectNotFoundError))]
    [SubTypeDiscriminator("OutOfScope", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentOutOfScopeError))]
    [SubTypeDiscriminator("OutOfStock", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLOutOfStockError))]
    [SubTypeDiscriminator("OverCapacity", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLOverCapacityError))]
    [SubTypeDiscriminator("OverlappingPriceValidity", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingPriceValidityError))]
    [SubTypeDiscriminator("OverlappingStandalonePriceValidity", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingStandalonePriceValidityError))]
    [SubTypeDiscriminator("PendingOperation", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLPendingOperationError))]
    [SubTypeDiscriminator("PriceChanged", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLPriceChangedError))]
    [SubTypeDiscriminator("ProductAssignmentMissing", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLProductAssignmentMissingError))]
    [SubTypeDiscriminator("ProductPresentWithDifferentVariantSelection", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLProductPresentWithDifferentVariantSelectionError))]
    [SubTypeDiscriminator("ProductSearchNotEnabled", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductSearchNotEnabledError))]
    [SubTypeDiscriminator("ProductsNotFound", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductsNotFoundError))]
    [SubTypeDiscriminator("ProjectNotConfiguredForLanguages", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLProjectNotConfiguredForLanguagesError))]
    [SubTypeDiscriminator("QueryComplexityLimitExceeded", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLQueryComplexityLimitExceededError))]
    [SubTypeDiscriminator("QueryTimedOut", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLQueryTimedOutError))]
    [SubTypeDiscriminator("QuoteRequestCreationFailed", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentQuoteRequestCreationFailedError))]
    [SubTypeDiscriminator("RecurringOrderFailure", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLRecurringOrderFailureError))]
    [SubTypeDiscriminator("ReferencedResourceNotFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLReferencedResourceNotFoundError))]
    [SubTypeDiscriminator("ReferenceExists", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLReferenceExistsError))]
    [SubTypeDiscriminator("RequiredField", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLRequiredFieldError))]
    [SubTypeDiscriminator("ResourceNotFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLResourceNotFoundError))]
    [SubTypeDiscriminator("ResourceSizeLimitExceeded", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLResourceSizeLimitExceededError))]
    [SubTypeDiscriminator("SearchDeactivated", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchDeactivatedError))]
    [SubTypeDiscriminator("SearchExecutionFailure", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchExecutionFailureError))]
    [SubTypeDiscriminator("SearchFacetPathNotFound", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchFacetPathNotFoundError))]
    [SubTypeDiscriminator("SearchFeatureNotEnabled", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchFeatureNotEnabledError))]
    [SubTypeDiscriminator("SearchIndexingInProgress", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchIndexingInProgressError))]
    [SubTypeDiscriminator("SearchNotReady", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchNotReadyError))]
    [SubTypeDiscriminator("SemanticError", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSemanticErrorError))]
    [SubTypeDiscriminator("ShippingMethodDoesNotMatchCart", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLShippingMethodDoesNotMatchCartError))]
    [SubTypeDiscriminator("ShoppingListCreationFailed", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListCreationFailedError))]
    [SubTypeDiscriminator("ShoppingListUnresolved", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListUnresolvedError))]
    [SubTypeDiscriminator("StoreAmbiguous", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreAmbiguousError))]
    [SubTypeDiscriminator("StoreCartDiscountsLimitReached", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLStoreCartDiscountsLimitReachedError))]
    [SubTypeDiscriminator("StoreDistributionChannelsUnsupported", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreDistributionChannelsUnsupportedError))]
    [SubTypeDiscriminator("StoreUnresolved", typeof(commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreUnresolvedError))]
    [SubTypeDiscriminator("SyntaxError", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSyntaxErrorError))]
    [SubTypeDiscriminator("TooManyRequests", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLTooManyRequestsError))]
    [SubTypeDiscriminator("Unauthorized", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLUnauthorizedError))]
    [SubTypeDiscriminator("ValidityLockConflict", typeof(commercetools.Sdk.Api.Models.Errors.GraphQLValidityLockConflictError))]
    public partial interface IGraphQLErrorObject
    {
        string Code { get; set; }

        static commercetools.Sdk.Api.Models.Errors.GraphQLAnonymousIdAlreadyInUseError AnonymousIdAlreadyInUse(Action<commercetools.Sdk.Api.Models.Errors.GraphQLAnonymousIdAlreadyInUseError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLAnonymousIdAlreadyInUseError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLAssociateMissingPermissionError AssociateMissingPermission(Action<commercetools.Sdk.Api.Models.Errors.GraphQLAssociateMissingPermissionError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLAssociateMissingPermissionError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionAlreadyExistsError AttributeDefinitionAlreadyExists(Action<commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionAlreadyExistsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionAlreadyExistsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionTypeConflictError AttributeDefinitionTypeConflict(Action<commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionTypeConflictError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLAttributeDefinitionTypeConflictError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLAttributeNameDoesNotExistError AttributeNameDoesNotExist(Action<commercetools.Sdk.Api.Models.Errors.GraphQLAttributeNameDoesNotExistError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLAttributeNameDoesNotExistError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLBadGatewayError BadGateway(Action<commercetools.Sdk.Api.Models.Errors.GraphQLBadGatewayError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLBadGatewayError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLBulkOperationMaxItemsExceededError BulkOperationMaxItemsExceeded(Action<commercetools.Sdk.Api.Models.Errors.GraphQLBulkOperationMaxItemsExceededError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLBulkOperationMaxItemsExceededError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitAmbiguousError BusinessUnitAmbiguous(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitAmbiguousError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitAmbiguousError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitLimitExceededError BusinessUnitLimitExceeded(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitLimitExceededError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitLimitExceededError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitUnresolvedError BusinessUnitUnresolved(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitUnresolvedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentBusinessUnitUnresolvedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLConcurrentModificationError ConcurrentModification(Action<commercetools.Sdk.Api.Models.Errors.GraphQLConcurrentModificationError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLConcurrentModificationError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLContentTooLargeError ContentTooLarge(Action<commercetools.Sdk.Api.Models.Errors.GraphQLContentTooLargeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLContentTooLargeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLCountryNotConfiguredInStoreError CountryNotConfiguredInStore(Action<commercetools.Sdk.Api.Models.Errors.GraphQLCountryNotConfiguredInStoreError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLCountryNotConfiguredInStoreError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDiscountCodeNonApplicableError DiscountCodeNonApplicable(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDiscountCodeNonApplicableError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDiscountCodeNonApplicableError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValueError DuplicateAttributeValue(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValueError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValueError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValuesError DuplicateAttributeValues(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValuesError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateAttributeValuesError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateEnumValuesError DuplicateEnumValues(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateEnumValuesError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateEnumValuesError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldError DuplicateField(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldWithConflictingResourceError DuplicateFieldWithConflictingResource(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldWithConflictingResourceError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateFieldWithConflictingResourceError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceKeyError DuplicatePriceKey(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceKeyError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceKeyError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceScopeError DuplicatePriceScope(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceScopeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicatePriceScopeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateStandalonePriceScopeError DuplicateStandalonePriceScope(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateStandalonePriceScopeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateStandalonePriceScopeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateVariantValuesError DuplicateVariantValues(Action<commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateVariantValuesError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLDuplicateVariantValuesError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLEditPreviewFailedError EditPreviewFailed(Action<commercetools.Sdk.Api.Models.Errors.GraphQLEditPreviewFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLEditPreviewFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyAlreadyExistsError EnumKeyAlreadyExists(Action<commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyAlreadyExistsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyAlreadyExistsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyDoesNotExistError EnumKeyDoesNotExist(Action<commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyDoesNotExistError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLEnumKeyDoesNotExistError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLEnumValueIsUsedError EnumValueIsUsed(Action<commercetools.Sdk.Api.Models.Errors.GraphQLEnumValueIsUsedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLEnumValueIsUsedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLEnumValuesMustMatchError EnumValuesMustMatch(Action<commercetools.Sdk.Api.Models.Errors.GraphQLEnumValuesMustMatchError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLEnumValuesMustMatchError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExactLockConflictError ExactLockConflict(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExactLockConflictError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExactLockConflictError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerEmailTokenError ExpiredCustomerEmailToken(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerEmailTokenError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerEmailTokenError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerPasswordTokenError ExpiredCustomerPasswordToken(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerPasswordTokenError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExpiredCustomerPasswordTokenError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionBadResponseError ExtensionBadResponse(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionBadResponseError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionBadResponseError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooDeepError ExtensionChainTooDeep(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooDeepError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooDeepError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooWideError ExtensionChainTooWide(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooWideError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionChainTooWideError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionCircularDependencyError ExtensionCircularDependency(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionCircularDependencyError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionCircularDependencyError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionDependencyExistsError ExtensionDependencyExists(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionDependencyExistsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionDependencyExistsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionNoResponseError ExtensionNoResponse(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionNoResponseError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionNoResponseError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionPredicateEvaluationFailedError ExtensionPredicateEvaluationFailed(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionPredicateEvaluationFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionPredicateEvaluationFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExtensionUpdateActionsFailedError ExtensionUpdateActionsFailed(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExtensionUpdateActionsFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExtensionUpdateActionsFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLExternalOAuthFailedError ExternalOAuthFailed(Action<commercetools.Sdk.Api.Models.Errors.GraphQLExternalOAuthFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLExternalOAuthFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentExtractionFailedError ExtractionFailed(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentExtractionFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentExtractionFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentFeatureDisabledError FeatureDisabled(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentFeatureDisabledError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentFeatureDisabledError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLFeatureRemovedError FeatureRemoved(Action<commercetools.Sdk.Api.Models.Errors.GraphQLFeatureRemovedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLFeatureRemovedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLGeneralError General(Action<commercetools.Sdk.Api.Models.Errors.GraphQLGeneralError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLGeneralError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInsufficientScopeError InsufficientScope(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInsufficientScopeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInsufficientScopeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInternalConstraintViolatedError InternalConstraintViolated(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInternalConstraintViolatedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInternalConstraintViolatedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidTokenError InvalidToken(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidTokenError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidTokenError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCredentialsError InvalidCredentials(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCredentialsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCredentialsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCurrentPasswordError InvalidCurrentPassword(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCurrentPasswordError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidCurrentPasswordError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidFieldError InvalidField(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidFieldError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidFieldError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidInputError InvalidInput(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidInputError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidInputError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidItemShippingDetailsError InvalidItemShippingDetails(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidItemShippingDetailsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidItemShippingDetailsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidJsonInputError InvalidJsonInput(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidJsonInputError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidJsonInputError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidOperationError InvalidOperation(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidOperationError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidOperationError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLInvalidSubjectError InvalidSubject(Action<commercetools.Sdk.Api.Models.Errors.GraphQLInvalidSubjectError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLInvalidSubjectError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLLanguageNotConfiguredError LanguageNotConfigured(Action<commercetools.Sdk.Api.Models.Errors.GraphQLLanguageNotConfiguredError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLLanguageNotConfiguredError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLLanguageUsedInStoresError LanguageUsedInStores(Action<commercetools.Sdk.Api.Models.Errors.GraphQLLanguageUsedInStoresError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLLanguageUsedInStoresError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityAboveLimitError LineItemQuantityAboveLimit(Action<commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityAboveLimitError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityAboveLimitError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityBelowLimitError LineItemQuantityBelowLimit(Action<commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityBelowLimitError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLLineItemQuantityBelowLimitError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLLockedFieldError LockedField(Action<commercetools.Sdk.Api.Models.Errors.GraphQLLockedFieldError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLLockedFieldError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMatchingPriceNotFoundError MatchingPriceNotFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMatchingPriceNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMatchingPriceNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMaxCartDiscountsReachedError MaxCartDiscountsReached(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMaxCartDiscountsReachedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMaxCartDiscountsReachedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMaxDiscountGroupsReachedError MaxDiscountGroupsReached(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMaxDiscountGroupsReachedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMaxDiscountGroupsReachedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMaxResourceLimitExceededError MaxResourceLimitExceeded(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMaxResourceLimitExceededError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMaxResourceLimitExceededError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMaxStoreReferencesReachedError MaxStoreReferencesReached(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMaxStoreReferencesReachedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMaxStoreReferencesReachedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCountryError MissingCountry(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCountryError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCountryError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCurrencyError MissingCurrency(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCurrencyError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCurrencyError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCustomerEmailError MissingCustomerEmail(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCustomerEmailError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingCustomerEmailError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingEntityTypeError MissingEntityType(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingEntityTypeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingEntityTypeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMissingRoleOnChannelError MissingRoleOnChannel(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMissingRoleOnChannelError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMissingRoleOnChannelError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingShoppingListNameError MissingShoppingListName(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingShoppingListNameError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentMissingShoppingListNameError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMissingTaxRateForCountryError MissingTaxRateForCountry(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMissingTaxRateForCountryError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMissingTaxRateForCountryError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLMoneyOverflowError MoneyOverflow(Action<commercetools.Sdk.Api.Models.Errors.GraphQLMoneyOverflowError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLMoneyOverflowError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentNoLineItemsExtractedError NoLineItemsExtracted(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentNoLineItemsExtractedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentNoLineItemsExtractedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLNoMatchingProductDiscountFoundError NoMatchingProductDiscountFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLNoMatchingProductDiscountFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLNoMatchingProductDiscountFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLObjectNotFoundError ObjectNotFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLObjectNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLObjectNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentOutOfScopeError OutOfScope(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentOutOfScopeError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentOutOfScopeError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLOutOfStockError OutOfStock(Action<commercetools.Sdk.Api.Models.Errors.GraphQLOutOfStockError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLOutOfStockError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLOverCapacityError OverCapacity(Action<commercetools.Sdk.Api.Models.Errors.GraphQLOverCapacityError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLOverCapacityError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingPriceValidityError OverlappingPriceValidity(Action<commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingPriceValidityError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingPriceValidityError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingStandalonePriceValidityError OverlappingStandalonePriceValidity(Action<commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingStandalonePriceValidityError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLOverlappingStandalonePriceValidityError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLPendingOperationError PendingOperation(Action<commercetools.Sdk.Api.Models.Errors.GraphQLPendingOperationError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLPendingOperationError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLPriceChangedError PriceChanged(Action<commercetools.Sdk.Api.Models.Errors.GraphQLPriceChangedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLPriceChangedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLProductAssignmentMissingError ProductAssignmentMissing(Action<commercetools.Sdk.Api.Models.Errors.GraphQLProductAssignmentMissingError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLProductAssignmentMissingError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLProductPresentWithDifferentVariantSelectionError ProductPresentWithDifferentVariantSelection(Action<commercetools.Sdk.Api.Models.Errors.GraphQLProductPresentWithDifferentVariantSelectionError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLProductPresentWithDifferentVariantSelectionError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductSearchNotEnabledError ProductSearchNotEnabled(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductSearchNotEnabledError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductSearchNotEnabledError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductsNotFoundError ProductsNotFound(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductsNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentProductsNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLProjectNotConfiguredForLanguagesError ProjectNotConfiguredForLanguages(Action<commercetools.Sdk.Api.Models.Errors.GraphQLProjectNotConfiguredForLanguagesError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLProjectNotConfiguredForLanguagesError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLQueryComplexityLimitExceededError QueryComplexityLimitExceeded(Action<commercetools.Sdk.Api.Models.Errors.GraphQLQueryComplexityLimitExceededError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLQueryComplexityLimitExceededError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLQueryTimedOutError QueryTimedOut(Action<commercetools.Sdk.Api.Models.Errors.GraphQLQueryTimedOutError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLQueryTimedOutError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentQuoteRequestCreationFailedError QuoteRequestCreationFailed(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentQuoteRequestCreationFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentQuoteRequestCreationFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLRecurringOrderFailureError RecurringOrderFailure(Action<commercetools.Sdk.Api.Models.Errors.GraphQLRecurringOrderFailureError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLRecurringOrderFailureError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLReferencedResourceNotFoundError ReferencedResourceNotFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLReferencedResourceNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLReferencedResourceNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLReferenceExistsError ReferenceExists(Action<commercetools.Sdk.Api.Models.Errors.GraphQLReferenceExistsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLReferenceExistsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLRequiredFieldError RequiredField(Action<commercetools.Sdk.Api.Models.Errors.GraphQLRequiredFieldError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLRequiredFieldError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLResourceNotFoundError ResourceNotFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLResourceNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLResourceNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLResourceSizeLimitExceededError ResourceSizeLimitExceeded(Action<commercetools.Sdk.Api.Models.Errors.GraphQLResourceSizeLimitExceededError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLResourceSizeLimitExceededError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchDeactivatedError SearchDeactivated(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchDeactivatedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchDeactivatedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchExecutionFailureError SearchExecutionFailure(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchExecutionFailureError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchExecutionFailureError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchFacetPathNotFoundError SearchFacetPathNotFound(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchFacetPathNotFoundError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchFacetPathNotFoundError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchFeatureNotEnabledError SearchFeatureNotEnabled(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchFeatureNotEnabledError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchFeatureNotEnabledError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchIndexingInProgressError SearchIndexingInProgress(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchIndexingInProgressError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchIndexingInProgressError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSearchNotReadyError SearchNotReady(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSearchNotReadyError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSearchNotReadyError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSemanticErrorError SemanticError(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSemanticErrorError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSemanticErrorError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLShippingMethodDoesNotMatchCartError ShippingMethodDoesNotMatchCart(Action<commercetools.Sdk.Api.Models.Errors.GraphQLShippingMethodDoesNotMatchCartError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLShippingMethodDoesNotMatchCartError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListCreationFailedError ShoppingListCreationFailed(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListCreationFailedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListCreationFailedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListUnresolvedError ShoppingListUnresolved(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListUnresolvedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentShoppingListUnresolvedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreAmbiguousError StoreAmbiguous(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreAmbiguousError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreAmbiguousError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLStoreCartDiscountsLimitReachedError StoreCartDiscountsLimitReached(Action<commercetools.Sdk.Api.Models.Errors.GraphQLStoreCartDiscountsLimitReachedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLStoreCartDiscountsLimitReachedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreDistributionChannelsUnsupportedError StoreDistributionChannelsUnsupported(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreDistributionChannelsUnsupportedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreDistributionChannelsUnsupportedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreUnresolvedError StoreUnresolved(Action<commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreUnresolvedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.GraphQLAgentStoreUnresolvedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLSyntaxErrorError SyntaxError(Action<commercetools.Sdk.Api.Models.Errors.GraphQLSyntaxErrorError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLSyntaxErrorError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLTooManyRequestsError TooManyRequests(Action<commercetools.Sdk.Api.Models.Errors.GraphQLTooManyRequestsError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLTooManyRequestsError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLUnauthorizedError Unauthorized(Action<commercetools.Sdk.Api.Models.Errors.GraphQLUnauthorizedError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLUnauthorizedError();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Errors.GraphQLValidityLockConflictError ValidityLockConflict(Action<commercetools.Sdk.Api.Models.Errors.GraphQLValidityLockConflictError> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Errors.GraphQLValidityLockConflictError();
            init?.Invoke(t);
            return t;
        }
    }
}
