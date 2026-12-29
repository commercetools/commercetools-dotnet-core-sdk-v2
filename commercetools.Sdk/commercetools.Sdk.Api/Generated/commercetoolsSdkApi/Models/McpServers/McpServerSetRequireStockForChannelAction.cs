

namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetRequireStockForChannelAction : IMcpServerSetRequireStockForChannelAction
    {
        public string Action { get; set; }

        public bool RequireStockForChannel { get; set; }
        public McpServerSetRequireStockForChannelAction()
        {
            this.Action = "setRequireStockForChannel";
        }
    }
}
