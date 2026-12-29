using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxClassRatesDraft : ITaxClassRatesDraft
    {
        public string TaxClass { get; set; }

        public IList<ITaxClassRate> Rates { get; set; }

        public IEnumerable<ITaxClassRate> RatesEnumerable { set => Rates = value.ToList(); }
    }
}
