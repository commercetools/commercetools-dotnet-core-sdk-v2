using commercetools.Sdk.Api.Models.Stores;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetStoreAction))]
    public partial interface IMcpServerSetStoreAction : IMcpServerUpdateAction
    {
        IStoreKeyReference Store { get; set; }

    }
}
