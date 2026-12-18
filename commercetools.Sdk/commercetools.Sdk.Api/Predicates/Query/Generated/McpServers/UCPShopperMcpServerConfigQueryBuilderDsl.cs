using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class UCPShopperMcpServerConfigQueryBuilderDsl
    {
        public UCPShopperMcpServerConfigQueryBuilderDsl()
        {
        }

        public static UCPShopperMcpServerConfigQueryBuilderDsl Of()
        {
            return new UCPShopperMcpServerConfigQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> MajorVersion()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("majorVersion")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> Url()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("url")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> Tools()
        {
            return new ComparableCollectionPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("tools")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl> ToolCustomizations(
            Func<commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("toolCustomizations"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl> ToolCustomizations()
        {
            return new CollectionPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("toolCustomizations")),
                    p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of));
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl> JsonOutputFiltering(
            Func<commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("jsonOutputFiltering"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigQueryBuilderDsl.Of);
        }

        public CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl> Store(
            Func<commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("store"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> Locale()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("locale")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl> DistributionChannel(
            Func<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("distributionChannel"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigQueryBuilderDsl.Of);
        }

        public CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl> SupplyChannel(
            Func<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("supplyChannel"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> CurrencyCode()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("currencyCode")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, bool> RequireStockForChannel()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("requireStockForChannel")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string> InventoryMode()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("inventoryMode")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigQueryBuilderDsl>(p, UCPShopperMcpServerConfigQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
