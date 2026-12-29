using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Variants
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Variants.VariantSetTaxClassAction))]
    public partial interface IVariantSetTaxClassAction : IVariantUpdateAction
    {
        string TaxClass { get; set; }

        bool? Staged { get; set; }

    }
}
