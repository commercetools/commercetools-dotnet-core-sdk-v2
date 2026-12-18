using commercetools.Sdk.Api.Models.Channels;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetDistributionChannelAction))]
    public partial interface IMcpServerSetDistributionChannelAction : IMcpServerUpdateAction
    {
        IChannelReference DistributionChannel { get; set; }

    }
}
