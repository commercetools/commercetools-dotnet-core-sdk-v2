using commercetools.Sdk.Api.Models.Common;
using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.ProductDiscounts
{

    public partial class ProductDiscountValueFixedDraft : IProductDiscountValueFixedDraft
    {
        public string Type { get; set; }

        public IList<ITypedMoneyDraft> Money { get; set; }

        public IEnumerable<ITypedMoneyDraft> MoneyEnumerable { set => Money = value.ToList(); }
        public ProductDiscountValueFixedDraft()
        {
            this.Type = "fixed";
        }
    }
}
