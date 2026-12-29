

namespace commercetools.Sdk.Api.Models.Products
{

    public partial class ProductSetProductVariantTaxClassAction : IProductSetProductVariantTaxClassAction
    {
        public string Action { get; set; }

        public long? VariantId { get; set; }

        public string Sku { get; set; }

        public string TaxClass { get; set; }

        public bool? Staged { get; set; }
        public ProductSetProductVariantTaxClassAction()
        {
            this.Action = "setProductVariantTaxClass";
        }
    }
}
