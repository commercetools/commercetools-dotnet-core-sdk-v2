namespace commercetools.Sdk.Api.Models.Errors
{

    public partial class GraphQLSearchFeatureNotEnabledError : IGraphQLSearchFeatureNotEnabledError
    {
        public string Code { get; set; }
        public GraphQLSearchFeatureNotEnabledError()
        {
            this.Code = "SearchFeatureNotEnabled";
        }
    }
}
