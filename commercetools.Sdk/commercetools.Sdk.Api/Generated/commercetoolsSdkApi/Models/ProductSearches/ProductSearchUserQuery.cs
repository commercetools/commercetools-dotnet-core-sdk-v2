

namespace commercetools.Sdk.Api.Models.ProductSearches
{

    public partial class ProductSearchUserQuery : IProductSearchUserQuery
    {
        public string Value { get; set; }

        public string Language { get; set; }

        public IProductSearchUserQueryMode Mode { get; set; }
    }
}
