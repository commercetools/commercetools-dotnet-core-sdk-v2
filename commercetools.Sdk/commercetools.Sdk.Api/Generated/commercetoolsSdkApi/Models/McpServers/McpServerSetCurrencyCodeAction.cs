

namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetCurrencyCodeAction : IMcpServerSetCurrencyCodeAction
    {
        public string Action { get; set; }

        public string CurrencyCode { get; set; }
        public McpServerSetCurrencyCodeAction()
        {
            this.Action = "setCurrencyCode";
        }
    }
}
