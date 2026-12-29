

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxCategoryRemoveTaxClassAction : ITaxCategoryRemoveTaxClassAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }
        public TaxCategoryRemoveTaxClassAction()
        {
            this.Action = "removeTaxClass";
        }
    }
}
