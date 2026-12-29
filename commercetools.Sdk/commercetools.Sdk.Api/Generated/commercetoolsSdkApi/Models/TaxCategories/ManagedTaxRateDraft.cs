using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class ManagedTaxRateDraft : IManagedTaxRateDraft
    {
        public string Name { get; set; }

        public decimal? Amount { get; set; }

        public string Country { get; set; }

        public string State { get; set; }

        public IList<ISubRate> SubRates { get; set; }

        public IEnumerable<ISubRate> SubRatesEnumerable { set => SubRates = value.ToList(); }

        public ITaxRoundingTarget TaxRoundingTarget { get; set; }
    }
}
