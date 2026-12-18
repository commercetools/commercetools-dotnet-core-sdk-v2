

namespace commercetools.Sdk.Api.Models.Variants
{

    public partial class VariantSetTaxClassAction : IVariantSetTaxClassAction
    {
        public string Action { get; set; }

        public string TaxClass { get; set; }

        public bool? Staged { get; set; }
        public VariantSetTaxClassAction()
        {
            this.Action = "setTaxClass";
        }
    }
}
