using commercetools.Sdk.Api.Models.Common;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Messages
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Messages.StandalonePriceTaxBasisSetMessage))]
    public partial interface IStandalonePriceTaxBasisSetMessage : IMessage
    {
        ITaxBasis TaxBasis { get; set; }

        ITaxBasis OldTaxBasis { get; set; }

    }
}
