using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeManagedTaxRateAction))]
    public partial interface ITaxCategoryChangeManagedTaxRateAction : ITaxCategoryUpdateAction
    {
        string Key { get; set; }

        IManagedTaxRateDraft Rate { get; set; }

    }
}
