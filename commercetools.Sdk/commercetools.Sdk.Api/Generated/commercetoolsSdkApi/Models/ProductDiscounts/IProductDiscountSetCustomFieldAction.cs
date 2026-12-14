using System;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.ProductDiscounts
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.ProductDiscounts.ProductDiscountSetCustomFieldAction))]
    public partial interface IProductDiscountSetCustomFieldAction : IProductDiscountUpdateAction
    {
        string Name { get; set; }

        Object Value { get; set; }

    }
}
