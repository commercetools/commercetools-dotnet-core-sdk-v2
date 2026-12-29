using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Projects
{
    [TypeDiscriminator(nameof(Action))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.Projects.ProjectUpdateAction))]
    [SubTypeDiscriminator("changeBusinessUnitSearchStatus", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitSearchStatusAction))]
    [SubTypeDiscriminator("changeCartsConfiguration", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeCartsConfigurationAction))]
    [SubTypeDiscriminator("changeCountries", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeCountriesAction))]
    [SubTypeDiscriminator("changeCountryTaxRateFallbackEnabled", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeCountryTaxRateFallbackEnabledAction))]
    [SubTypeDiscriminator("changeCurrencies", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeCurrenciesAction))]
    [SubTypeDiscriminator("changeCustomerSearchStatus", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeCustomerSearchStatusAction))]
    [SubTypeDiscriminator("changeLanguages", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeLanguagesAction))]
    [SubTypeDiscriminator("changeMessagesConfiguration", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeMessagesConfigurationAction))]
    [SubTypeDiscriminator("changeMyBusinessUnitStatusOnCreation", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitStatusOnCreationAction))]
    [SubTypeDiscriminator("changeName", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeNameAction))]
    [SubTypeDiscriminator("changeOrderSearchStatus", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeOrderSearchStatusAction))]
    [SubTypeDiscriminator("changePriceRoundingMode", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangePriceRoundingModeAction))]
    [SubTypeDiscriminator("changeProductSearchIndexingEnabled", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeProductSearchIndexingEnabledAction))]
    [SubTypeDiscriminator("changeShoppingListsConfiguration", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeShoppingListsConfigurationAction))]
    [SubTypeDiscriminator("changeTaxRoundingMode", typeof(commercetools.Sdk.Api.Models.Projects.ProjectChangeTaxRoundingModeAction))]
    [SubTypeDiscriminator("setDiscountsConfiguration", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetDiscountsConfigurationAction))]
    [SubTypeDiscriminator("setExternalIdpSettings", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetExternalIdpSettingsAction))]
    [SubTypeDiscriminator("setExternalOAuth", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetExternalOAuthAction))]
    [SubTypeDiscriminator("setMyBusinessUnitAssociateRoleOnCreation", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetBusinessUnitAssociateRoleOnCreationAction))]
    [SubTypeDiscriminator("setProductCatalogModel", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetProductCatalogModelAction))]
    [SubTypeDiscriminator("setReleaseExpiredReservations", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetReleaseExpiredReservationsAction))]
    [SubTypeDiscriminator("setReservationExpirationInMinutes", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetReservationExpirationInMinutesAction))]
    [SubTypeDiscriminator("setShippingRateInputType", typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetShippingRateInputTypeAction))]
    public partial interface IProjectUpdateAction
    {
        string Action { get; set; }

        static commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitSearchStatusAction ChangeBusinessUnitSearchStatus(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitSearchStatusAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitSearchStatusAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeCartsConfigurationAction ChangeCartsConfiguration(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeCartsConfigurationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeCartsConfigurationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeCountriesAction ChangeCountries(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeCountriesAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeCountriesAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeCountryTaxRateFallbackEnabledAction ChangeCountryTaxRateFallbackEnabled(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeCountryTaxRateFallbackEnabledAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeCountryTaxRateFallbackEnabledAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeCurrenciesAction ChangeCurrencies(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeCurrenciesAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeCurrenciesAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeCustomerSearchStatusAction ChangeCustomerSearchStatus(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeCustomerSearchStatusAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeCustomerSearchStatusAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeLanguagesAction ChangeLanguages(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeLanguagesAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeLanguagesAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeMessagesConfigurationAction ChangeMessagesConfiguration(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeMessagesConfigurationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeMessagesConfigurationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitStatusOnCreationAction ChangeMyBusinessUnitStatusOnCreation(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitStatusOnCreationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeBusinessUnitStatusOnCreationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeNameAction ChangeName(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeNameAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeNameAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeOrderSearchStatusAction ChangeOrderSearchStatus(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeOrderSearchStatusAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeOrderSearchStatusAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangePriceRoundingModeAction ChangePriceRoundingMode(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangePriceRoundingModeAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangePriceRoundingModeAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeProductSearchIndexingEnabledAction ChangeProductSearchIndexingEnabled(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeProductSearchIndexingEnabledAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeProductSearchIndexingEnabledAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeShoppingListsConfigurationAction ChangeShoppingListsConfiguration(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeShoppingListsConfigurationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeShoppingListsConfigurationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectChangeTaxRoundingModeAction ChangeTaxRoundingMode(Action<commercetools.Sdk.Api.Models.Projects.ProjectChangeTaxRoundingModeAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectChangeTaxRoundingModeAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetDiscountsConfigurationAction SetDiscountsConfiguration(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetDiscountsConfigurationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetDiscountsConfigurationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetExternalIdpSettingsAction SetExternalIdpSettings(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetExternalIdpSettingsAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetExternalIdpSettingsAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetExternalOAuthAction SetExternalOAuth(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetExternalOAuthAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetExternalOAuthAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetBusinessUnitAssociateRoleOnCreationAction SetMyBusinessUnitAssociateRoleOnCreation(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetBusinessUnitAssociateRoleOnCreationAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetBusinessUnitAssociateRoleOnCreationAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetProductCatalogModelAction SetProductCatalogModel(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetProductCatalogModelAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetProductCatalogModelAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetReleaseExpiredReservationsAction SetReleaseExpiredReservations(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetReleaseExpiredReservationsAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetReleaseExpiredReservationsAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetReservationExpirationInMinutesAction SetReservationExpirationInMinutes(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetReservationExpirationInMinutesAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetReservationExpirationInMinutesAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.ProjectSetShippingRateInputTypeAction SetShippingRateInputType(Action<commercetools.Sdk.Api.Models.Projects.ProjectSetShippingRateInputTypeAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.ProjectSetShippingRateInputTypeAction();
            init?.Invoke(t);
            return t;
        }
    }
}
