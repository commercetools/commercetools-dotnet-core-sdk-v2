using commercetools.Sdk.Api.Models.Channels;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetSupplyChannelAction))]
    public partial interface IMcpServerSetSupplyChannelAction : IMcpServerUpdateAction
    {
        IChannelReference SupplyChannel { get; set; }

    }
}
