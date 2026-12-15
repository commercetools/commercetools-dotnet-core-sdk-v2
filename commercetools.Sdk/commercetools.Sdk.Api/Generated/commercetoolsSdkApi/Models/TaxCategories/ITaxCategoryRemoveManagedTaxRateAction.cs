using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveManagedTaxRateAction))]
    public partial interface ITaxCategoryRemoveManagedTaxRateAction : ITaxCategoryUpdateAction
    {
        string Key { get; set; }

        string Country { get; set; }

        string State { get; set; }

    }
}
