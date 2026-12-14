using commercetools.Sdk.Api.Models.Warnings;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Agents
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Agents.AgentProductsNotAvailableWarning))]
    public partial interface IAgentProductsNotAvailableWarning : IWarningObject
    {
        new string Code { get; set; }

        new string Message { get; set; }

        IList<IAgentUnavailableProduct> UnavailableProducts { get; set; }

        IEnumerable<IAgentUnavailableProduct> UnavailableProductsEnumerable { set => UnavailableProducts = value.ToList(); }

    }
}
