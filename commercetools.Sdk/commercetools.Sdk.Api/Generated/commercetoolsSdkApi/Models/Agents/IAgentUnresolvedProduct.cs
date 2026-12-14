using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Agents
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Agents.AgentUnresolvedProduct))]
    public partial interface IAgentUnresolvedProduct
    {
        string Product { get; set; }

        IList<string> Identifiers { get; set; }

        IEnumerable<string> IdentifiersEnumerable { set => Identifiers = value.ToList(); }

        IAgentUnresolvedProductReason Reason { get; set; }

    }
}
