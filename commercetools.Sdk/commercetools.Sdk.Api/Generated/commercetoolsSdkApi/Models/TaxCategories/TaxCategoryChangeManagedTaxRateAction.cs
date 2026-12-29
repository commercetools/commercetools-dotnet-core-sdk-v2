

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryChangeManagedTaxRateAction : ITaxCategoryChangeManagedTaxRateAction
    {
        public string Action { get; set; }

        public string Key { get; set; }

        public IManagedTaxRateDraft Rate { get; set; }
        public TaxCategoryChangeManagedTaxRateAction()
        {
            this.Action = "changeManagedTaxRate";
        }
    }
}
