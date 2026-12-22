

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryRemoveTaxClassRateAction : ITaxCategoryRemoveTaxClassRateAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }

        public string Country { get; set; }

        public string State { get; set; }
        public TaxCategoryRemoveTaxClassRateAction()
        {
            this.Action = "removeTaxClassRate";
        }
    }
}
