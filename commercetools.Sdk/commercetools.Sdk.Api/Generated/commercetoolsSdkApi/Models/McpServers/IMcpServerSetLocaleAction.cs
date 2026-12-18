using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetLocaleAction))]
    public partial interface IMcpServerSetLocaleAction : IMcpServerUpdateAction
    {
        string Locale { get; set; }

    }
}
