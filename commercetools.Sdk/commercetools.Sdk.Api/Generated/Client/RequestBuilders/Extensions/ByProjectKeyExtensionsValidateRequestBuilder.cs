using commercetools.Base.Client;
using commercetools.Base.Serialization;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Client.RequestBuilders.Extensions
{

    public partial class ByProjectKeyExtensionsValidateRequestBuilder
    {

        private IClient ApiHttpClient { get; }

        private ISerializerService SerializerService { get; }

        private string ProjectKey { get; }

        public ByProjectKeyExtensionsValidateRequestBuilder(IClient apiHttpClient, ISerializerService serializerService, string projectKey)
        {
            this.ApiHttpClient = apiHttpClient;
            this.SerializerService = serializerService;
            this.ProjectKey = projectKey;
        }

        public ByProjectKeyExtensionsValidatePost Post(commercetools.Sdk.Api.Models.Extensions.IExtensionDraft extensionDraft)
        {
            return new ByProjectKeyExtensionsValidatePost(ApiHttpClient, SerializerService, ProjectKey, extensionDraft);
        }

    }
}
