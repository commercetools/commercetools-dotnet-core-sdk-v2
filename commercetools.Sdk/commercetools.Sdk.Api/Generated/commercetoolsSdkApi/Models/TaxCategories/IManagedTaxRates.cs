using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.ManagedTaxRates))]
    public partial interface IManagedTaxRates
    {
        string Key { get; set; }

        IList<ITaxRate> Rates { get; set; }

        IEnumerable<ITaxRate> RatesEnumerable { set => Rates = value.ToList(); }

    }
}
