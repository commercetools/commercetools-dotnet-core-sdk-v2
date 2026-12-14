using commercetools.Sdk.Api.Models.Common;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.ProductDiscounts
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.ProductDiscounts.ProductDiscountValueFixed))]
    public partial interface IProductDiscountValueFixed : IProductDiscountValue
    {
        IList<ITypedMoney> Money { get; set; }

        IEnumerable<ITypedMoney> MoneyEnumerable { set => Money = value.ToList(); }

    }
}
