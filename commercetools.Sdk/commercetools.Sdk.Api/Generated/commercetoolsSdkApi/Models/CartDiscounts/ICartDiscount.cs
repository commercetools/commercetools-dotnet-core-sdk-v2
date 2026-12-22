using commercetools.Sdk.Api.Models.Common;
using commercetools.Sdk.Api.Models.DiscountGroups;
using commercetools.Sdk.Api.Models.RecurringOrders;
using commercetools.Sdk.Api.Models.Stores;
using commercetools.Sdk.Api.Models.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.CartDiscounts
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.CartDiscounts.CartDiscount))]
    public partial interface ICartDiscount : IBaseResource
    {
        new string Id { get; set; }

        new long Version { get; set; }

        new DateTime CreatedAt { get; set; }

        new DateTime LastModifiedAt { get; set; }

        ILastModifiedBy LastModifiedBy { get; set; }

        ICreatedBy CreatedBy { get; set; }

        ILocalizedString Name { get; set; }

        string Key { get; set; }

        ILocalizedString Description { get; set; }

        ICartDiscountValue Value { get; set; }

        string CartPredicate { get; set; }

        ICartDiscountTarget Target { get; set; }

        string SortOrder { get; set; }

        IList<IStoreKeyReference> Stores { get; set; }

        IEnumerable<IStoreKeyReference> StoresEnumerable { set => Stores = value.ToList(); }

        bool IsActive { get; set; }

        DateTime? ValidFrom { get; set; }

        DateTime? ValidUntil { get; set; }

        bool RequiresDiscountCode { get; set; }

        IList<IReference> References { get; set; }

        IEnumerable<IReference> ReferencesEnumerable { set => References = value.ToList(); }

        IStackingMode StackingMode { get; set; }

        ICustomFields Custom { get; set; }

        IDiscountGroupReference DiscountGroup { get; set; }

        IRecurringOrderScope RecurringOrderScope { get; set; }

        bool ParticipateInBestDealSelection { get; set; }

    }
}
