using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [TypeDiscriminator(nameof(Type))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerConfig))]
    [SubTypeDiscriminator("CommerceMCP", typeof(commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfig))]
    [SubTypeDiscriminator("UCPShopperMCP", typeof(commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfig))]
    public partial interface IMcpServerConfig
    {
        string Type { get; set; }

        static commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfig CommerceMcp(Action<commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfig> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfig();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfig UcpShopperMcp(Action<commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfig> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfig();
            init?.Invoke(t);
            return t;
        }
    }
}
