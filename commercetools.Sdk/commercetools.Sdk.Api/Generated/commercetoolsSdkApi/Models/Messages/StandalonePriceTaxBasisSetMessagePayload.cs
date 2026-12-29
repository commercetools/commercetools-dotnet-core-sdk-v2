using commercetools.Sdk.Api.Models.Common;


namespace commercetools.Sdk.Api.Models.Messages
{

    public partial class StandalonePriceTaxBasisSetMessagePayload : IStandalonePriceTaxBasisSetMessagePayload
    {
        public string Type { get; set; }

        public ITaxBasis TaxBasis { get; set; }

        public ITaxBasis OldTaxBasis { get; set; }
        public StandalonePriceTaxBasisSetMessagePayload()
        {
            this.Type = "StandalonePriceTaxBasisSet";
        }
    }
}
