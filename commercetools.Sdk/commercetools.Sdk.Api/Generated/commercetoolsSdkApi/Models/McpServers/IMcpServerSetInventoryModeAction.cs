using commercetools.Sdk.Api.Models.Carts;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetInventoryModeAction))]
    public partial interface IMcpServerSetInventoryModeAction : IMcpServerUpdateAction
    {
        IInventoryMode InventoryMode { get; set; }

    }
}
