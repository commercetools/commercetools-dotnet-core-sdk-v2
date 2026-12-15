using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class ManagedTaxRates : IManagedTaxRates
    {
        public string Key { get; set; }

        public IList<ITaxRate> Rates { get; set; }

        public IEnumerable<ITaxRate> RatesEnumerable { set => Rates = value.ToList(); }
    }
}
