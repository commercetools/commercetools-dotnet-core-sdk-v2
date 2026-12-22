using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [TypeDiscriminator(nameof(Type))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerConfigDraft))]
    [SubTypeDiscriminator("CommerceMCP", typeof(commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfigDraft))]
    [SubTypeDiscriminator("UCPShopperMCP", typeof(commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfigDraft))]
    public partial interface IMcpServerConfigDraft
    {
        string Type { get; set; }

        static commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfigDraft CommerceMcp(Action<commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfigDraft> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.McpServers.CommerceMcpServerConfigDraft();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfigDraft UcpShopperMcp(Action<commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfigDraft> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfigDraft();
            init?.Invoke(t);
            return t;
        }
    }
}
