namespace commercetools.Sdk.Api.Models.Errors
{

    public partial class GraphQLLanguageNotConfiguredError : IGraphQLLanguageNotConfiguredError
    {
        public string Code { get; set; }
        public GraphQLLanguageNotConfiguredError()
        {
            this.Code = "LanguageNotConfigured";
        }
    }
}
