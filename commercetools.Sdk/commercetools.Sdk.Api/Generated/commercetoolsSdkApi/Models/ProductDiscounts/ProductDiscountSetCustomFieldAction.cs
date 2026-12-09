using System;

namespace commercetools.Sdk.Api.Models.ProductDiscounts
{

    public partial class ProductDiscountSetCustomFieldAction : IProductDiscountSetCustomFieldAction
    {
        public string Action { get; set; }

        public string Name { get; set; }

        public Object Value { get; set; }
        public ProductDiscountSetCustomFieldAction()
        {
            this.Action = "setCustomField";
        }
    }
}
