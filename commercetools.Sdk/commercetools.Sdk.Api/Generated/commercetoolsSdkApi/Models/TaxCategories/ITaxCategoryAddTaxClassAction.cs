using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxClassAction))]
    public partial interface ITaxCategoryAddTaxClassAction : ITaxCategoryUpdateAction
    {
        string TaxClass { get; set; }

        IList<ITaxClassRate> Rates { get; set; }

        IEnumerable<ITaxClassRate> RatesEnumerable { set => Rates = value.ToList(); }

    }
}
