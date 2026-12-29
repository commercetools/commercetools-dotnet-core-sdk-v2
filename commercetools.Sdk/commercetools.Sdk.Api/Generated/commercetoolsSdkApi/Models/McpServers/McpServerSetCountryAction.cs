

namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetCountryAction : IMcpServerSetCountryAction
    {
        public string Action { get; set; }

        public string Country { get; set; }
        public McpServerSetCountryAction()
        {
            this.Action = "setCountry";
        }
    }
}
