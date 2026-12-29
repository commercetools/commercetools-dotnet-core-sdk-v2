using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.ManagedTaxRatesDraft))]
    public partial interface IManagedTaxRatesDraft
    {
        string Key { get; set; }

        IList<IManagedTaxRateDraft> Rates { get; set; }

        IEnumerable<IManagedTaxRateDraft> RatesEnumerable { set => Rates = value.ToList(); }

    }
}
