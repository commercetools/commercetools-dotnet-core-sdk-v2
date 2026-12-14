using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Agents
{

    public partial class AgentProductsNotAvailableWarning : IAgentProductsNotAvailableWarning
    {
        public string Code { get; set; }

        public string Message { get; set; }

        public IList<IAgentUnavailableProduct> UnavailableProducts { get; set; }

        public IEnumerable<IAgentUnavailableProduct> UnavailableProductsEnumerable { set => UnavailableProducts = value.ToList(); }
        public AgentProductsNotAvailableWarning()
        {
            this.Code = "ProductsNotAvailable";
        }
    }
}
