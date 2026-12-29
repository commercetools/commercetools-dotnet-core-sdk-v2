using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Warnings
{
    [TypeDiscriminator(nameof(Code))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.Warnings.WarningObject))]
    [SubTypeDiscriminator("CannotChangeReservationExpiry", typeof(commercetools.Sdk.Api.Models.Warnings.CannotChangeReservationExpiryWarning))]
    [SubTypeDiscriminator("CannotCreateReservation", typeof(commercetools.Sdk.Api.Models.Warnings.CannotCreateReservationWarning))]
    [SubTypeDiscriminator("CannotUpdateReservation", typeof(commercetools.Sdk.Api.Models.Warnings.CannotUpdateReservationWarning))]
    [SubTypeDiscriminator("CustomFieldsMisconfigured", typeof(commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsMisconfiguredWarning))]
    [SubTypeDiscriminator("CustomFieldsNotExtracted", typeof(commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsNotExtractedWarning))]
    [SubTypeDiscriminator("FileNotProcessed", typeof(commercetools.Sdk.Api.Models.Agents.AgentFileNotProcessedWarning))]
    [SubTypeDiscriminator("ImageProcessingOngoing", typeof(commercetools.Sdk.Api.Models.Warnings.ImageProcessingOngoingWarning))]
    [SubTypeDiscriminator("ProductsNotAvailable", typeof(commercetools.Sdk.Api.Models.Agents.AgentProductsNotAvailableWarning))]
    [SubTypeDiscriminator("ProductsNotFound", typeof(commercetools.Sdk.Api.Models.Agents.AgentProductsNotFoundWarning))]
    [SubTypeDiscriminator("RequiredCustomFieldsMissing", typeof(commercetools.Sdk.Api.Models.Agents.AgentRequiredCustomFieldsMissingWarning))]
    [SubTypeDiscriminator("StoreSettingOngoing", typeof(commercetools.Sdk.Api.Models.Warnings.StoreSettingOngoingWarning))]
    public partial interface IWarningObject
    {
        string Code { get; set; }

        string Message { get; set; }

        static commercetools.Sdk.Api.Models.Warnings.CannotChangeReservationExpiryWarning CannotChangeReservationExpiry(Action<commercetools.Sdk.Api.Models.Warnings.CannotChangeReservationExpiryWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Warnings.CannotChangeReservationExpiryWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Warnings.CannotCreateReservationWarning CannotCreateReservation(Action<commercetools.Sdk.Api.Models.Warnings.CannotCreateReservationWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Warnings.CannotCreateReservationWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Warnings.CannotUpdateReservationWarning CannotUpdateReservation(Action<commercetools.Sdk.Api.Models.Warnings.CannotUpdateReservationWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Warnings.CannotUpdateReservationWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsMisconfiguredWarning CustomFieldsMisconfigured(Action<commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsMisconfiguredWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsMisconfiguredWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsNotExtractedWarning CustomFieldsNotExtracted(Action<commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsNotExtractedWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentCustomFieldsNotExtractedWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentFileNotProcessedWarning FileNotProcessed(Action<commercetools.Sdk.Api.Models.Agents.AgentFileNotProcessedWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentFileNotProcessedWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Warnings.ImageProcessingOngoingWarning ImageProcessingOngoing(Action<commercetools.Sdk.Api.Models.Warnings.ImageProcessingOngoingWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Warnings.ImageProcessingOngoingWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentProductsNotAvailableWarning ProductsNotAvailable(Action<commercetools.Sdk.Api.Models.Agents.AgentProductsNotAvailableWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentProductsNotAvailableWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentProductsNotFoundWarning ProductsNotFound(Action<commercetools.Sdk.Api.Models.Agents.AgentProductsNotFoundWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentProductsNotFoundWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Agents.AgentRequiredCustomFieldsMissingWarning RequiredCustomFieldsMissing(Action<commercetools.Sdk.Api.Models.Agents.AgentRequiredCustomFieldsMissingWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Agents.AgentRequiredCustomFieldsMissingWarning();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.Warnings.StoreSettingOngoingWarning StoreSettingOngoing(Action<commercetools.Sdk.Api.Models.Warnings.StoreSettingOngoingWarning> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.Warnings.StoreSettingOngoingWarning();
            init?.Invoke(t);
            return t;
        }
    }
}
