using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Projects
{
    [TypeDiscriminator(nameof(TokenEndpointAuthMethod))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.Projects.IdpClientCredentials))]
    [SubTypeDiscriminator("client_secret_basic", typeof(commercetools.Sdk.Api.Models.Projects.IdpClientSecretBasic))]
    [SubTypeDiscriminator("client_secret_post", typeof(commercetools.Sdk.Api.Models.Projects.IdpClientSecretPost))]
    public partial interface IIdpClientCredentials
    {
        string TokenEndpointAuthMethod { get; set; }

        string ClientId { get; set; }

        static commercetools.Sdk.Api.Models.Projects.IdpClientSecretBasic ClientSecretBasic(Action<commercetools.Sdk.Api.Models.Projects.IdpClientSecretBasic> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.IdpClientSecretBasic();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Projects.IdpClientSecretPost ClientSecretPost(Action<commercetools.Sdk.Api.Models.Projects.IdpClientSecretPost> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Projects.IdpClientSecretPost();
            init?.Invoke(t);
            return t;
        }
    }
}
