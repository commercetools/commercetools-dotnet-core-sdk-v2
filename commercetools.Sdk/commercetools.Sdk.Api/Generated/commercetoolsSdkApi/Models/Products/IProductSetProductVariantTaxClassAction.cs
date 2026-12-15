using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Products
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Products.ProductSetProductVariantTaxClassAction))]
    public partial interface IProductSetProductVariantTaxClassAction : IProductUpdateAction
    {
        long? VariantId { get; set; }

        string Sku { get; set; }

        string TaxClass { get; set; }

        bool? Staged { get; set; }

    }
}
