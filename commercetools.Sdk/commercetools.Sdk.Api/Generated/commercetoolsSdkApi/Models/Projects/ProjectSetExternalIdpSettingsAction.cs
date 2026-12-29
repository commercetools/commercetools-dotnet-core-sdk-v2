

namespace commercetools.Sdk.Api.Models.Projects
{

    public partial class ProjectSetExternalIdpSettingsAction : IProjectSetExternalIdpSettingsAction
    {
        public string Action { get; set; }

        public IExternalIdpSettings ExternalIdpSettings { get; set; }
        public ProjectSetExternalIdpSettingsAction()
        {
            this.Action = "setExternalIdpSettings";
        }
    }
}
