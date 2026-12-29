

namespace commercetools.Sdk.Api.Models.Projects
{

    public partial class IdpClientSecretPost : IIdpClientSecretPost
    {
        public string TokenEndpointAuthMethod { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }
        public IdpClientSecretPost()
        {
            this.TokenEndpointAuthMethod = "client_secret_post";
        }
    }
}
