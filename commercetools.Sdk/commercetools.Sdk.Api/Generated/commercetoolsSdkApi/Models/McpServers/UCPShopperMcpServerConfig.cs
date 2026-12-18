using commercetools.Sdk.Api.Models.Carts;
using commercetools.Sdk.Api.Models.Channels;
using commercetools.Sdk.Api.Models.Stores;
using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.McpServers
{

    public partial class UCPShopperMcpServerConfig : IUCPShopperMcpServerConfig
    {
        public string Type { get; set; }

        public string MajorVersion { get; set; }

        public string Url { get; set; }

        public IList<IMcpServerTool> Tools { get; set; }

        public IEnumerable<IMcpServerTool> ToolsEnumerable { set => Tools = value.ToList(); }

        public IList<IToolCustomization> ToolCustomizations { get; set; }

        public IEnumerable<IToolCustomization> ToolCustomizationsEnumerable { set => ToolCustomizations = value.ToList(); }

        public IMcpServerJsonOutputFiltering JsonOutputFiltering { get; set; }

        public IStoreKeyReference Store { get; set; }

        public string Country { get; set; }

        public string Locale { get; set; }

        public IChannelReference DistributionChannel { get; set; }

        public IChannelReference SupplyChannel { get; set; }

        public string CurrencyCode { get; set; }

        public bool RequireStockForChannel { get; set; }

        public IInventoryMode InventoryMode { get; set; }
        public UCPShopperMcpServerConfig()
        {
            this.Type = "UCPShopperMCP";
        }
    }
}
