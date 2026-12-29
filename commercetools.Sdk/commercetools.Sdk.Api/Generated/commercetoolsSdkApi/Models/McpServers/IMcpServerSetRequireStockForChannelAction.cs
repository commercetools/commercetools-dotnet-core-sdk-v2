using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetRequireStockForChannelAction))]
    public partial interface IMcpServerSetRequireStockForChannelAction : IMcpServerUpdateAction
    {
        bool RequireStockForChannel { get; set; }

    }
}
