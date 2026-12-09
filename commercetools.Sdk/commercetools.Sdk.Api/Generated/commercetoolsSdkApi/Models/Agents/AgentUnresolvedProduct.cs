using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Agents
{

    public partial class AgentUnresolvedProduct : IAgentUnresolvedProduct
    {
        public string Product { get; set; }

        public IList<string> Identifiers { get; set; }

        public IEnumerable<string> IdentifiersEnumerable { set => Identifiers = value.ToList(); }

        public IAgentUnresolvedProductReason Reason { get; set; }
    }
}
