using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Errors
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Errors.SearchFeatureNotEnabledError))]
    public partial interface ISearchFeatureNotEnabledError : IErrorObject
    {
        new string Code { get; set; }

        new string Message { get; set; }

    }
}
