using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxClassRate))]
    public partial interface ITaxClassRate
    {
        string Country { get; set; }

        string State { get; set; }

        string ManagedRate { get; set; }

    }
}
