using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Projects
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Projects.IdpClientSecretBasic))]
    public partial interface IIdpClientSecretBasic : IIdpClientCredentials
    {
        string ClientSecret { get; set; }

    }
}
