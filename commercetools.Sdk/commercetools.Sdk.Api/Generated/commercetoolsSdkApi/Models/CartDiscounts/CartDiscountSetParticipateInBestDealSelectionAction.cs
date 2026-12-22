

namespace commercetools.Sdk.Api.Models.CartDiscounts
{

    public partial class CartDiscountSetParticipateInBestDealSelectionAction : ICartDiscountSetParticipateInBestDealSelectionAction
    {
        public string Action { get; set; }

        public bool ParticipateInBestDealSelection { get; set; }
        public CartDiscountSetParticipateInBestDealSelectionAction()
        {
            this.Action = "setParticipateInBestDealSelection";
        }
    }
}
