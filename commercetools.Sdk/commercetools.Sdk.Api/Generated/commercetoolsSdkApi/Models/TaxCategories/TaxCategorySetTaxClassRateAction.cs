

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategorySetTaxClassRateAction : ITaxCategorySetTaxClassRateAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }

        public string Country { get; set; }

        public string State { get; set; }

        public string ManagedRate { get; set; }
        public TaxCategorySetTaxClassRateAction()
        {
            this.Action = "setTaxClassRate";
        }
    }
}
