using System.Collections.Generic;
using commercetools.Base.CustomAttributes;

namespace commercetools.Sdk.Api.Models.Agents
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Agents.AgentCustomFieldLabels))]
    public partial interface IAgentCustomFieldLabels : IDictionary<string, string>
    {
    }
}
