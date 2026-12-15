

namespace commercetools.Sdk.Api.Models.TaxCategories
{

    public partial class TaxClassRate : ITaxClassRate
    {
        public string Country { get; set; }

        public string State { get; set; }

        public string ManagedRate { get; set; }
    }
}
