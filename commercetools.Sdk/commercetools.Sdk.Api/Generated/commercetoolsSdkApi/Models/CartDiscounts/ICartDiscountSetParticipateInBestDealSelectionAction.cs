using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.CartDiscounts
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.CartDiscounts.CartDiscountSetParticipateInBestDealSelectionAction))]
    public partial interface ICartDiscountSetParticipateInBestDealSelectionAction : ICartDiscountUpdateAction
    {
        bool ParticipateInBestDealSelection { get; set; }

    }
}
