using System.Collections.Generic;
using System.Linq;

namespace commercetools.Sdk.Api.Models.Projects
{

    public partial class ExternalIdpSettings : IExternalIdpSettings
    {
        public string DiscoveryUrl { get; set; }

        public IList<string> AllowedAudiences { get; set; }

        public IEnumerable<string> AllowedAudiencesEnumerable { set => AllowedAudiences = value.ToList(); }

        public IIdpClientCredentials ClientAuthentication { get; set; }
    }
}
