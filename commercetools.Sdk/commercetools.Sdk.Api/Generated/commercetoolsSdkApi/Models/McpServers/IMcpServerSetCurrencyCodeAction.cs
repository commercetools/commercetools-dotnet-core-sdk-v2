using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetCurrencyCodeAction))]
    public partial interface IMcpServerSetCurrencyCodeAction : IMcpServerUpdateAction
    {
        string CurrencyCode { get; set; }

    }
}
