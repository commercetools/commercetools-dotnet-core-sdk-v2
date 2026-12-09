using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Agents
{

    public partial class AgentProductsNotFoundError : IAgentProductsNotFoundError
    {
        public string Code { get; set; }

        public string Message { get; set; }

        public IList<IAgentUnresolvedProduct> UnresolvedProducts { get; set; }

        public IEnumerable<IAgentUnresolvedProduct> UnresolvedProductsEnumerable { set => UnresolvedProducts = value.ToList(); }
        public AgentProductsNotFoundError()
        {
            this.Code = "ProductsNotFound";
        }
    }
}
