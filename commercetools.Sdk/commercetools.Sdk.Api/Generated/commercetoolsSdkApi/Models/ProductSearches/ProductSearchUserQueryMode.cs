using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using commercetools.Base.CustomAttributes;
using commercetools.Base.Models;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.ProductSearches
{
    public enum ProductSearchUserQueryMode
    {
        [Description("lexical")]
        Lexical,

        [Description("semantic")]
        Semantic,

        [Description("hybrid")]
        Hybrid
    }

    public class ProductSearchUserQueryModeWrapper : IProductSearchUserQueryMode
    {
        public string JsonName { get; internal set; }
        public ProductSearchUserQueryMode? Value { get; internal set; }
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

    [EnumInterfaceCreator(typeof(IProductSearchUserQueryMode), "FindEnum")]
    public interface IProductSearchUserQueryMode : IJsonName, IEnumerable<char>
    {
        public static IProductSearchUserQueryMode Lexical = new ProductSearchUserQueryModeWrapper
        { Value = ProductSearchUserQueryMode.Lexical, JsonName = "lexical" };

        public static IProductSearchUserQueryMode Semantic = new ProductSearchUserQueryModeWrapper
        { Value = ProductSearchUserQueryMode.Semantic, JsonName = "semantic" };

        public static IProductSearchUserQueryMode Hybrid = new ProductSearchUserQueryModeWrapper
        { Value = ProductSearchUserQueryMode.Hybrid, JsonName = "hybrid" };

        ProductSearchUserQueryMode? Value { get; }

        static IProductSearchUserQueryMode[] Values()
        {
            return new[]
            {
                 Lexical ,
                 Semantic ,
                 Hybrid
             };
        }
        static IProductSearchUserQueryMode FindEnum(string value)
        {
            return Values().FirstOrDefault(origin => origin.JsonName == value) ?? new ProductSearchUserQueryModeWrapper() { JsonName = value };
        }
    }
}
