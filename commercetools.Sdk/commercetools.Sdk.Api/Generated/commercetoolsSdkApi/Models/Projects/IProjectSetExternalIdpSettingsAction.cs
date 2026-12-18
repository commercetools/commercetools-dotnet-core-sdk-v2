using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Projects
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.Projects.ProjectSetExternalIdpSettingsAction))]
    public partial interface IProjectSetExternalIdpSettingsAction : IProjectUpdateAction
    {
        IExternalIdpSettings ExternalIdpSettings { get; set; }

    }
}
