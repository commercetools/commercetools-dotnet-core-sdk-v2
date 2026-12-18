using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryAddTaxClassAction : ITaxCategoryAddTaxClassAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }

        public IList<ITaxClassRate> Rates { get; set; }

        public IEnumerable<ITaxClassRate> RatesEnumerable { set => Rates = value.ToList(); }
        public TaxCategoryAddTaxClassAction()
        {
            this.Action = "addTaxClass";
        }
    }
}
