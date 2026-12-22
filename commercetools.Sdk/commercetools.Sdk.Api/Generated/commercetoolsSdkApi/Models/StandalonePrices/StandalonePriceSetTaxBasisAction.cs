using commercetools.Sdk.Api.Models.Common;


namespace commercetools.Sdk.Api.Models.StandalonePrices
{

    public partial class StandalonePriceSetTaxBasisAction : IStandalonePriceSetTaxBasisAction
    {
        public string Action { get; set; }

        public ITaxBasis TaxBasis { get; set; }
        public StandalonePriceSetTaxBasisAction()
        {
            this.Action = "setTaxBasis";
        }
    }
}
