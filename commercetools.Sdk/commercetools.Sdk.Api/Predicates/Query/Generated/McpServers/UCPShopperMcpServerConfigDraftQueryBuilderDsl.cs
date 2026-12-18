using System;

// ReSharper disable CheckNamespace
namespace commercetools.Sdk.Api.Predicates.Query.McpServers
{

    public partial class UCPShopperMcpServerConfigDraftQueryBuilderDsl
    {
        public UCPShopperMcpServerConfigDraftQueryBuilderDsl()
        {
        }

        public static UCPShopperMcpServerConfigDraftQueryBuilderDsl Of()
        {
            return new UCPShopperMcpServerConfigDraftQueryBuilderDsl();
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> Type()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("type")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> MajorVersion()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("majorVersion")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparableCollectionPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> Tools()
        {
            return new ComparableCollectionPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("tools")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl> ToolCustomizations(
            Func<commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("toolCustomizations"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.McpServers.ToolCustomizationQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of);
        }
        public ICollectionPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl> ToolCustomizations()
        {
            return new CollectionPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("toolCustomizations")),
                    p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of));
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl> JsonOutputFiltering(
            Func<commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("jsonOutputFiltering"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.McpServers.McpServerJsonOutputFilteringQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of);
        }

        public CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl> Store(
            Func<commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("store"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Stores.StoreKeyReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> Country()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("country")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> Locale()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("locale")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl> DistributionChannel(
            Func<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("distributionChannel"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of);
        }

        public CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl> SupplyChannel(
            Func<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl, CombinationQueryPredicate<commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl>> fn)
        {
            return new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(ContainerQueryPredicate.Of()
                .Parent(ConstantQueryPredicate.Of().Constant("supplyChannel"))
                .Inner(fn.Invoke(commercetools.Sdk.Api.Predicates.Query.Channels.ChannelReferenceQueryBuilderDsl.Of())),
                UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of);
        }

        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> CurrencyCode()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("currencyCode")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, bool> RequireStockForChannel()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, bool>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("requireStockForChannel")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }
        public IComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string> InventoryMode()
        {
            return new ComparisonPredicateBuilder<UCPShopperMcpServerConfigDraftQueryBuilderDsl, string>(BinaryQueryPredicate.Of().Left(new ConstantQueryPredicate("inventoryMode")),
            p => new CombinationQueryPredicate<UCPShopperMcpServerConfigDraftQueryBuilderDsl>(p, UCPShopperMcpServerConfigDraftQueryBuilderDsl.Of),
            PredicateFormatter.Format);
        }

    }
}
