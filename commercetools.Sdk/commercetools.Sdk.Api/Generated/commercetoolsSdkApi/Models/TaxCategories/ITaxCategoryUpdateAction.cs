using commercetools.Base.CustomAttributes;
using System;
// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.TaxCategories
{
    [TypeDiscriminator(nameof(Action))]
    [DefaultTypeDiscriminator(typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryUpdateAction))]
    [SubTypeDiscriminator("addManagedTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddManagedTaxRateAction))]
    [SubTypeDiscriminator("addTaxClass", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxClassAction))]
    [SubTypeDiscriminator("addTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxRateAction))]
    [SubTypeDiscriminator("changeManagedTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeManagedTaxRateAction))]
    [SubTypeDiscriminator("changeName", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeNameAction))]
    [SubTypeDiscriminator("removeManagedTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveManagedTaxRateAction))]
    [SubTypeDiscriminator("removeTaxClass", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassAction))]
    [SubTypeDiscriminator("removeTaxClassRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassRateAction))]
    [SubTypeDiscriminator("removeTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxRateAction))]
    [SubTypeDiscriminator("replaceTaxRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryReplaceTaxRateAction))]
    [SubTypeDiscriminator("setDescription", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetDescriptionAction))]
    [SubTypeDiscriminator("setKey", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetKeyAction))]
    [SubTypeDiscriminator("setTaxClassRate", typeof(commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetTaxClassRateAction))]
    public partial interface ITaxCategoryUpdateAction
    {
        string Action { get; set; }

        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddManagedTaxRateAction AddManagedTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddManagedTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddManagedTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxClassAction AddTaxClass(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxClassAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxClassAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxRateAction AddTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryAddTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeManagedTaxRateAction ChangeManagedTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeManagedTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeManagedTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeNameAction ChangeName(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeNameAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryChangeNameAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveManagedTaxRateAction RemoveManagedTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveManagedTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveManagedTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassAction RemoveTaxClass(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassRateAction RemoveTaxClassRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxClassRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxRateAction RemoveTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryRemoveTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryReplaceTaxRateAction ReplaceTaxRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryReplaceTaxRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategoryReplaceTaxRateAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetDescriptionAction SetDescription(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetDescriptionAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetDescriptionAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetKeyAction SetKey(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetKeyAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetKeyAction();
            init?.Invoke(t);
            return t;
        }
        static commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetTaxClassRateAction SetTaxClassRate(Action<commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetTaxClassRateAction> init = null)
        {
            var t = new commercetools.Sdk.Api.Models.TaxCategories.TaxCategorySetTaxClassRateAction();
            init?.Invoke(t);
            return t;
        }
    }
}
