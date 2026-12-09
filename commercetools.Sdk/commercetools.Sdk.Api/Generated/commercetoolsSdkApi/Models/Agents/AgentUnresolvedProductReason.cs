using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using commercetools.Base.CustomAttributes;
using commercetools.Base.Models;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Models.Agents
{
    public enum AgentUnresolvedProductReason
    {
        [Description("Deactivated")]
        Deactivated,

        [Description("NoSku")]
        NoSku,

        [Description("TextLineItem")]
        TextLineItem,

        [Description("Unpriced")]
        Unpriced
    }

    public class AgentUnresolvedProductReasonWrapper : IAgentUnresolvedProductReason
    {
        public string JsonName { get; internal set; }
        public AgentUnresolvedProductReason? Value { get; internal set; }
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

    [EnumInterfaceCreator(typeof(IAgentUnresolvedProductReason), "FindEnum")]
    public interface IAgentUnresolvedProductReason : IJsonName, IEnumerable<char>
    {
        public static IAgentUnresolvedProductReason Deactivated = new AgentUnresolvedProductReasonWrapper
        { Value = AgentUnresolvedProductReason.Deactivated, JsonName = "Deactivated" };

        public static IAgentUnresolvedProductReason NoSku = new AgentUnresolvedProductReasonWrapper
        { Value = AgentUnresolvedProductReason.NoSku, JsonName = "NoSku" };

        public static IAgentUnresolvedProductReason TextLineItem = new AgentUnresolvedProductReasonWrapper
        { Value = AgentUnresolvedProductReason.TextLineItem, JsonName = "TextLineItem" };

        public static IAgentUnresolvedProductReason Unpriced = new AgentUnresolvedProductReasonWrapper
        { Value = AgentUnresolvedProductReason.Unpriced, JsonName = "Unpriced" };

        AgentUnresolvedProductReason? Value { get; }

        static IAgentUnresolvedProductReason[] Values()
        {
            return new[]
            {
                 Deactivated ,
                 NoSku ,
                 TextLineItem ,
                 Unpriced
             };
        }
        static IAgentUnresolvedProductReason FindEnum(string value)
        {
            return Values().FirstOrDefault(origin => origin.JsonName == value) ?? new AgentUnresolvedProductReasonWrapper() { JsonName = value };
        }
    }
}
