namespace commercetools.Sdk.Api.Models.Errors
{

    public partial class LanguageNotConfiguredError : ILanguageNotConfiguredError
    {
        public string Code { get; set; }

        public string Message { get; set; }
        public LanguageNotConfiguredError()
        {
            this.Code = "LanguageNotConfigured";
        }
    }
}
