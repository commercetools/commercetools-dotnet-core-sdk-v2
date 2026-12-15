using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetTaxClassRateAction))]
    public partial interface ITaxCategorySetTaxClassRateAction : ITaxCategoryUpdateAction
    {
        string TaxClass { get; set; }

        string Country { get; set; }

        string State { get; set; }

        string ManagedRate { get; set; }

    }
}
