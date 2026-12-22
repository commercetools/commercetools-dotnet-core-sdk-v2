

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryRemoveManagedTaxRateAction : ITaxCategoryRemoveManagedTaxRateAction
    {
        public string Action { get; set; }

        public string Key { get; set; }

        public string Country { get; set; }

        public string State { get; set; }
        public TaxCategoryRemoveManagedTaxRateAction()
        {
            this.Action = "removeManagedTaxRate";
        }
    }
}
