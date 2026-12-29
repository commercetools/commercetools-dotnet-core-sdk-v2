using commercetools.Sdk.Api.Models.Channels;
using commercetools.Sdk.Api.Models.Common;
using commercetools.Sdk.Api.Models.CustomerGroups;
using commercetools.Sdk.Api.Models.RecurrencePolicies;
using commercetools.Sdk.Api.Models.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.StandalonePrices
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.StandalonePrices.StandalonePriceDraft))]
    public partial interface IStandalonePriceDraft
    {
        string Key { get; set; }

        string Sku { get; set; }

        IMoney Value { get; set; }

        ITaxBasis TaxBasis { get; set; }

        string Country { get; set; }

        ICustomerGroupResourceIdentifier CustomerGroup { get; set; }

        IChannelResourceIdentifier Channel { get; set; }

        DateTime? ValidFrom { get; set; }

        DateTime? ValidUntil { get; set; }

        IList<IPriceTierDraft> Tiers { get; set; }

        IEnumerable<IPriceTierDraft> TiersEnumerable { set => Tiers = value.ToList(); }

        IDiscountedPriceDraft Discounted { get; set; }

        ICustomFieldsDraft Custom { get; set; }

        IRecurrencePolicyResourceIdentifier RecurrencePolicy { get; set; }

        IStagedPriceDraft Staged { get; set; }

        bool? Active { get; set; }

    }
}
