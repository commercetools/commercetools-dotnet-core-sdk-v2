using commercetools.Sdk.Api.Models.Carts;
using commercetools.Sdk.Api.Models.Channels;
using commercetools.Sdk.Api.Models.Stores;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.McpServers
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.McpServers.UCPShopperMcpServerConfig))]
    public partial interface IUCPShopperMcpServerConfig : IMcpServerConfig
    {
        string MajorVersion { get; set; }

        string Url { get; set; }

        IList<IMcpServerTool> Tools { get; set; }

        IEnumerable<IMcpServerTool> ToolsEnumerable { set => Tools = value.ToList(); }

        IList<IToolCustomization> ToolCustomizations { get; set; }

        IEnumerable<IToolCustomization> ToolCustomizationsEnumerable { set => ToolCustomizations = value.ToList(); }

        IMcpServerJsonOutputFiltering JsonOutputFiltering { get; set; }

        IStoreKeyReference Store { get; set; }

        string Country { get; set; }

        string Locale { get; set; }

        IChannelReference DistributionChannel { get; set; }

        IChannelReference SupplyChannel { get; set; }

        string CurrencyCode { get; set; }

        bool RequireStockForChannel { get; set; }

        IInventoryMode InventoryMode { get; set; }

    }
}
