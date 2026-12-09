using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Agents
{

    public partial class AgentUnavailableProduct : IAgentUnavailableProduct
    {
        public string Sku { get; set; }

        public IList<string> Products { get; set; }

        public IEnumerable<string> ProductsEnumerable { set => Products = value.ToList(); }
    }
}
