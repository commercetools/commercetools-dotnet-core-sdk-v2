

namespace commercetools.Sdk.Api.Models.Projects
{

    public partial class IdpClientSecretBasic : IIdpClientSecretBasic
    {
        public string TokenEndpointAuthMethod { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }
        public IdpClientSecretBasic()
        {
            this.TokenEndpointAuthMethod = "client_secret_basic";
        }
    }
}
