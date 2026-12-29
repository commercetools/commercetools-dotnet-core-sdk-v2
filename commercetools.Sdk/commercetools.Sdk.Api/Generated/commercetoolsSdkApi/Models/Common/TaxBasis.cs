using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using commercetools.Base.CustomAttributes;
using commercetools.Base.Models;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Common
{
    public enum TaxBasis
    {
        [Description("Gross")]
        Gross,

        [Description("Net")]
        Net
    }

    public class TaxBasisWrapper : ITaxBasis
    {
        public string JsonName { get; internal set; }
        public TaxBasis? Value { get; internal set; }
        public override string ToString()
        {
            return JsonName;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public new IEnumerator<char> GetEnumerator()
        {
            return JsonName.GetEnumerator();
        }
    }

    [EnumInterfaceCreator(typeof(ITaxBasis), "FindEnum")]
    public interface ITaxBasis : IJsonName, IEnumerable<char>
    {
        public static ITaxBasis Gross = new TaxBasisWrapper
        { Value = TaxBasis.Gross, JsonName = "Gross" };

        public static ITaxBasis Net = new TaxBasisWrapper
        { Value = TaxBasis.Net, JsonName = "Net" };

        TaxBasis? Value { get; }

        static ITaxBasis[] Values()
        {
            return new[]
            {
                 Gross ,
                 Net
             };
        }
        static ITaxBasis FindEnum(string value)
        {
            return Values().FirstOrDefault(origin => origin.JsonName == value) ?? new TaxBasisWrapper() { JsonName = value };
        }
    }
}
