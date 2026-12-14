using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.Warnings
{

    public partial class WarningObjectQueryBuilderDsl
    {
        public WarningObjectQueryBuilderDsl()
        {
        }

        public static WarningObjectQueryBuilderDsl Of()
        {
            return new WarningObjectQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<WarningObjectQueryBuilderDsl, string> Code()
        {
            return new ComparisonPredicateBuilder<WarningObjectQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("code")),
            p => new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(p, WarningObjectQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<WarningObjectQueryBuilderDsl, string> Message()
        {
            return new ComparisonPredicateBuilder<WarningObjectQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("message")),
            p => new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(p, WarningObjectQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsCustomFieldsMisconfigured(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsMisconfiguredWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsCustomFieldsNotExtracted(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsNotExtractedWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsNotExtractedWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentCustomFieldsNotExtractedWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsFileNotProcessed(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentFileNotProcessedWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentFileNotProcessedWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentFileNotProcessedWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsProductsNotAvailable(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotAvailableWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotAvailableWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotAvailableWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsProductsNotFound(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotFoundWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotFoundWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentProductsNotFoundWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsRequiredCustomFieldsMissing(
            Func<commercetools.Sdk.Api.Predicates.Query.Agents.AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Agents.AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Agents.AgentRequiredCustomFieldsMissingWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsCannotChangeReservationExpiry(
            Func<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotChangeReservationExpiryWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotChangeReservationExpiryWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Warnings.CannotChangeReservationExpiryWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsCannotCreateReservation(
            Func<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotCreateReservationWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotCreateReservationWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Warnings.CannotCreateReservationWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsCannotUpdateReservation(
            Func<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotUpdateReservationWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Warnings.CannotUpdateReservationWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Warnings.CannotUpdateReservationWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsImageProcessingOngoing(
            Func<commercetools.Sdk.Api.Predicates.Query.Warnings.ImageProcessingOngoingWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Warnings.ImageProcessingOngoingWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Warnings.ImageProcessingOngoingWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
        public CombinationQueryPredicate<WarningObjectQueryBuilderDsl> AsStoreSettingOngoing(
            Func<commercetools.Sdk.Api.Predicates.Query.Warnings.StoreSettingOngoingWarningQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Warnings.StoreSettingOngoingWarningQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<WarningObjectQueryBuilderDsl>(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Warnings.StoreSettingOngoingWarningQueryBuilderDsl.Of()),
                WarningObjectQueryBuilderDsl.Of);
        }
    }
}
