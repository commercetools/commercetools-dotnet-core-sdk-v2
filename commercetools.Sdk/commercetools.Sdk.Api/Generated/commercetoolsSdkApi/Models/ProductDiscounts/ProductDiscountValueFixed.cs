using commercetools.Sdk.Api.Models.Common;
using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.ProductDiscounts
{

    public partial class ProductDiscountValueFixed : IProductDiscountValueFixed
    {
        public string Type { get; set; }

        public IList<ITypedMoney> Money { get; set; }

        public IEnumerable<ITypedMoney> MoneyEnumerable { set => Money = value.ToList(); }
        public ProductDiscountValueFixed()
        {
            this.Type = "fixed";
        }
    }
}
