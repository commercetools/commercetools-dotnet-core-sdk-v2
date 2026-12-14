using commercetools.Sdk.Api.Models.Common;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.ProductDiscounts
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.ProductDiscounts.ProductDiscountValueFixedDraft))]
    public partial interface IProductDiscountValueFixedDraft : IProductDiscountValueDraft
    {
        IList<ITypedMoneyDraft> Money { get; set; }

        IEnumerable<ITypedMoneyDraft> MoneyEnumerable { set => Money = value.ToList(); }

    }
}
