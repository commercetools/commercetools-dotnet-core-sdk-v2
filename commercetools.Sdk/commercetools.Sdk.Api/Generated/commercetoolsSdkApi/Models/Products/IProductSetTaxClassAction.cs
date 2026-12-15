using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Products
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Products.ProductSetTaxClassAction))]
    public partial interface IProductSetTaxClassAction : IProductUpdateAction
    {
        string TaxClass { get; set; }

    }
}
