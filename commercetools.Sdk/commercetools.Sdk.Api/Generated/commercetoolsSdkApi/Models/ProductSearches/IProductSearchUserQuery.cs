using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.ProductSearches
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.ProductSearches.ProductSearchUserQuery))]
    public partial interface IProductSearchUserQuery
    {
        string Value { get; set; }

        string Language { get; set; }

        IProductSearchUserQueryMode Mode { get; set; }

    }
}
