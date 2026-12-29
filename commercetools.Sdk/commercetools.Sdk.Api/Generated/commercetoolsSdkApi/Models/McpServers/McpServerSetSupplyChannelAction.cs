using commercetools.Sdk.Api.Models.Channels;


namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetSupplyChannelAction : IMcpServerSetSupplyChannelAction
    {
        public string Action { get; set; }

        public IChannelReference SupplyChannel { get; set; }
        public McpServerSetSupplyChannelAction()
        {
            this.Action = "setSupplyChannel";
        }
    }
}
