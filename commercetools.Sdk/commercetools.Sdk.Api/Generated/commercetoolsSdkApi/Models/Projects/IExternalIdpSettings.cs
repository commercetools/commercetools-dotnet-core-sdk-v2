using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Projects
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Projects.ExternalIdpSettings))]
    public partial interface IExternalIdpSettings
    {
        string DiscoveryUrl { get; set; }

        IList<string> AllowedAudiences { get; set; }

        IEnumerable<string> AllowedAudiencesEnumerable { set => AllowedAudiences = value.ToList(); }

        IIdpClientCredentials ClientAuthentication { get; set; }

    }
}
