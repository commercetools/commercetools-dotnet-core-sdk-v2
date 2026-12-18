using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryDraft))]
    public partial interface ITaxCategoryDraft
    {
        string Name { get; set; }

        string Description { get; set; }

        IList<ITaxRateDraft> Rates { get; set; }

        IEnumerable<ITaxRateDraft> RatesEnumerable { set => Rates = value.ToList(); }

        IList<IManagedTaxRatesDraft> ManagedRates { get; set; }

        IEnumerable<IManagedTaxRatesDraft> ManagedRatesEnumerable { set => ManagedRates = value.ToList(); }

        IList<ITaxClassRatesDraft> ClassRates { get; set; }

        IEnumerable<ITaxClassRatesDraft> ClassRatesEnumerable { set => ClassRates = value.ToList(); }

        string Key { get; set; }

    }
}
