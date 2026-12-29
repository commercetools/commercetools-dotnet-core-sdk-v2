

namespace commercetools.Sdk.Api.Models.Products
{

    public partial class ProductSetTaxClassAction : IProductSetTaxClassAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }
        public ProductSetTaxClassAction()
        {
            this.Action = "setTaxClass";
        }
    }
}
