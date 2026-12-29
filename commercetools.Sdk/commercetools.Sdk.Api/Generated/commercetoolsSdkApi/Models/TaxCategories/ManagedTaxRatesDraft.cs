using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class ManagedTaxRatesDraft : IManagedTaxRatesDraft
    {
        public string Key { get; set; }

        public IList<IManagedTaxRateDraft> Rates { get; set; }

        public IEnumerable<IManagedTaxRateDraft> RatesEnumerable { set => Rates = value.ToList(); }
    }
}
