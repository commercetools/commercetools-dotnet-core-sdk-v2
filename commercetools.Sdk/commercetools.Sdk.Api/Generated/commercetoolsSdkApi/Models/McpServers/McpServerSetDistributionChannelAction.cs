using commercetools.Sdk.Api.Models.Channels;


namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetDistributionChannelAction : IMcpServerSetDistributionChannelAction
    {
        public string Action { get; set; }

        public IChannelReference DistributionChannel { get; set; }
        public McpServerSetDistributionChannelAction()
        {
            this.Action = "setDistributionChannel";
        }
    }
}
