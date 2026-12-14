using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Agents
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Agents.AgentUnavailableProduct))]
    public partial interface IAgentUnavailableProduct
    {
        string Sku { get; set; }

        IList<string> Products { get; set; }

        IEnumerable<string> ProductsEnumerable { set => Products = value.ToList(); }

    }
}
