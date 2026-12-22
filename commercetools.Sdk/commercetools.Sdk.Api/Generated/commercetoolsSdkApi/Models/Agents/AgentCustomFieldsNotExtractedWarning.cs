using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Agents
{

    public partial class AgentCustomFieldsNotExtractedWarning : IAgentCustomFieldsNotExtractedWarning
    {
        public string Code { get; set; }

        public string Message { get; set; }

        public string TypeName { get; set; }

        public IList<string> Fields { get; set; }

        public IEnumerable<string> FieldsEnumerable { set => Fields = value.ToList(); }

        public IAgentCustomFieldLabels Labels { get; set; }
        public AgentCustomFieldsNotExtractedWarning()
        {
            this.Code = "CustomFieldsNotExtracted";
        }
    }
}
