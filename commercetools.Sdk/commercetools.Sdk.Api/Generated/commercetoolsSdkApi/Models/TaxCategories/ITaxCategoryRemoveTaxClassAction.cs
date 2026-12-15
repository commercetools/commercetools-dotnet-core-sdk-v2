using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassAction))]
    public partial interface ITaxCategoryRemoveTaxClassAction : ITaxCategoryUpdateAction
    {
        string TaxClass { get; set; }

    }
}
