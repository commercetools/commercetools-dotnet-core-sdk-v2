using commercetools.Sdk.Api.Models.Stores;


namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetStoreAction : IMcpServerSetStoreAction
    {
        public string Action { get; set; }

        public IStoreKeyReference Store { get; set; }
        public McpServerSetStoreAction()
        {
            this.Action = "setStore";
        }
    }
}
