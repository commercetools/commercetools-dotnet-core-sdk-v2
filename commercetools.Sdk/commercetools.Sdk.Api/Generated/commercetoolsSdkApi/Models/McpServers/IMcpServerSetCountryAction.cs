using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.McpServerSetCountryAction))]
    public partial interface IMcpServerSetCountryAction : IMcpServerUpdateAction
    {
        string Country { get; set; }

    }
}
