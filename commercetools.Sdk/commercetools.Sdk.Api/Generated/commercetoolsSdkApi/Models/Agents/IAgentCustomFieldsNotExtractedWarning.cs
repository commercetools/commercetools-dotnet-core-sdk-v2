using commercetools.Sdk.Api.Models.Warnings;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Agents
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsNotExtractedWarning))]
    public partial interface IAgentCustomFieldsNotExtractedWarning : IWarningObject
    {
        new string Code { get; set; }

        new string Message { get; set; }

        string TypeName { get; set; }

        IList<string> Fields { get; set; }

        IEnumerable<string> FieldsEnumerable { set => Fields = value.ToList(); }

        IAgentCustomFieldLabels Labels { get; set; }

    }
}
