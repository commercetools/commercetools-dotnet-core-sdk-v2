using commercetools.Sdk.Api.Models.Types;


namespace commercetools.Sdk.Api.Models.ProductDiscounts
{

    public partial class ProductDiscountSetCustomTypeAction : IProductDiscountSetCustomTypeAction
    {
        public string Action { get; set; }

        public ITypeResourceIdentifier Type { get; set; }

        public IFieldContainer Fields { get; set; }
        public ProductDiscountSetCustomTypeAction()
        {
            this.Action = "setCustomType";
        }
    }
}
