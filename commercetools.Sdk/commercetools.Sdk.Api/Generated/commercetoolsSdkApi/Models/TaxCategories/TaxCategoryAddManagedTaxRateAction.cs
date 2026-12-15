

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryAddManagedTaxRateAction : ITaxCategoryAddManagedTaxRateAction
    {
        public string Action { get; set; }

        public string Key { get; set; }

        public IManagedTaxRateDraft Rate { get; set; }
        public TaxCategoryAddManagedTaxRateAction()
        {
            this.Action = "addManagedTaxRate";
        }
    }
}
