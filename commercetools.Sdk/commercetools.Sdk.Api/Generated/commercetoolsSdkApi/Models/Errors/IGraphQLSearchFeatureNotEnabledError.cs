using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Errors
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Errors.GraphQLSearchFeatureNotEnabledError))]
    public partial interface IGraphQLSearchFeatureNotEnabledError : IGraphQLErrorObject
    {
        new string Code { get; set; }

    }
}
