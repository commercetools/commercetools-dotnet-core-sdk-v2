using commercetools.Sdk.Api.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using commercetools.Base.CustomAttributes;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [DeserializeAs(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategory))]
    public partial interface ITaxCategory : IBaseResource
    {
        new string Id { get; set; }

        new long Version { get; set; }

        new DateTime CreatedAt { get; set; }

        new DateTime LastModifiedAt { get; set; }

        ILastModifiedBy LastModifiedBy { get; set; }

        ICreatedBy CreatedBy { get; set; }

        string Name { get; set; }

        string Description { get; set; }

        IList<ITaxRate> Rates { get; set; }

        IEnumerable<ITaxRate> RatesEnumerable { set => Rates = value.ToList(); }

        IList<ITaxClassRates> ClassRates { get; set; }

        IEnumerable<ITaxClassRates> ClassRatesEnumerable { set => ClassRates = value.ToList(); }

        IList<IManagedTaxRates> ManagedRates { get; set; }

        IEnumerable<IManagedTaxRates> ManagedRatesEnumerable { set => ManagedRates = value.ToList(); }

        string Key { get; set; }

    }
}
