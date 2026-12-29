using commercetools.Sdk.Api.Models.Carts;


namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class McpServerSetInventoryModeAction : IMcpServerSetInventoryModeAction
    {
        public string Action { get; set; }

        public IInventoryMode InventoryMode { get; set; }
        public McpServerSetInventoryModeAction()
        {
            this.Action = "setInventoryMode";
        }
    }
}
