

namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetLocaleAction : IMcpServerSetLocaleAction
    {
        public string Action { get; set; }

        public string Locale { get; set; }
        public McpServerSetLocaleAction()
        {
            this.Action = "setLocale";
        }
    }
}
