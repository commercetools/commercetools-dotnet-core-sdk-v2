namespace commercetools.Sdk.Api.Models.Errors
{

    public partial class SearchFeatureNotEnabledError : ISearchFeatureNotEnabledError
    {
        public string Code { get; set; }

        public string Message { get; set; }
        public SearchFeatureNotEnabledError()
        {
            this.Code = "SearchFeatureNotEnabled";
        }
    }
}
