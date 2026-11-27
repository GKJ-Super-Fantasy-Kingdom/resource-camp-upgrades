using System;
using System.Runtime.CompilerServices;
using BepInEx;
using HarmonyLib;
using SuperFantasyKingdom;
using SuperFantasyKingdom.Buildings;

namespace ResourceCampUpgrades
{
    [BepInPlugin(Id, "Resource Camp Upgrades", "0.1.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "gkj.sfk.resourcecampupgrades";
        private static readonly Guid SupportedGame = new Guid("da6b1cd7-6dac-4d65-8647-db23f22f811b");
        private Harmony harmony;

        internal static Plugin Instance { get; private set; }

        private void Awake()
        {
            if (typeof(BuildingResourceWorld).Module.ModuleVersionId != SupportedGame)
            {
                Logger.LogWarning("Resource Camp Upgrades requires the verified Super Fantasy Kingdom 0.8.070 build.");
                return;
            }

            try
            {
                harmony = new Harmony(Id);
                harmony.PatchAll(typeof(Plugin).Assembly);
                Instance = this;
            }
            catch (Exception error)
            {
                harmony?.UnpatchSelf();
                Logger.LogError(error);
            }
        }

        internal void LogNotificationError(Exception error) => Logger.LogWarning(error);

        private void OnDestroy()
        {
            Instance = null;
            harmony?.UnpatchSelf();
        }
    }

    internal static class Camps
    {
        private static readonly ConditionalWeakTable<BuildingResourceWorld, UpgradeState> Levels =
            new ConditionalWeakTable<BuildingResourceWorld, UpgradeState>();

        internal static UpgradeState State(BuildingResourceWorld site) => Levels.GetValue(site, _ => new UpgradeState());

        internal static bool IsCamp(BuildingResourceWorld site)
        {
            if (site == null)
                return false;

            string name = site.name;
            if (name.EndsWith("(Clone)", StringComparison.Ordinal))
                name = name.Substring(0, name.Length - "(Clone)".Length).TrimEnd();

            switch (name)
            {
                case "HumanFarmOutside":
                case "UndeadSewageOutside":
                    return site.GetResource() == ResourceType.Wheat;
                case "HumanLumberyardOutside":
                case "UndeadBoneyardOutside":
                    return site.GetResource() == ResourceType.Wood;
                case "HumanQuarryOutside":
                case "UndeadQuarryOutside":
                    return site.GetResource() == ResourceType.Stone;
                case "HumanGoldMineOutside":
                case "UndeadBloodOutside":
                    return site.GetResource() == ResourceType.Gold;
                default:
                    return false;
            }
        }

        internal static bool CanUse(BuildingResourceWorld site) =>
            Plugin.Instance != null && GameManager.Instance != null && GameManager.Instance.IsGameLoaded() &&
            IsCamp(site) && site.isActiveAndEnabled && !site.ShouldRemove();

        internal static bool TryPurchase(BuildingResourceWorld site, int quotedLevel)
        {
            if (!CanUse(site) || ResourceManager.Instance == null)
                return false;

            var resources = ResourceManager.Instance;
            if (!State(site).TryBuy(quotedLevel, resources.GetCoins(), unlocked: true, out int balance))
                return false;

            // SetCoins performs only the native field assignment. Publish the UI event after both
            // changes are committed, so reentrant or failing listeners cannot repeat the debit.
            resources.SetCoins(balance);
            try
            {
                resources.ResourceAmountChanged(ResourceType.Coins);
            }
            catch (Exception error)
            {
                Plugin.Instance?.LogNotificationError(error);
            }

            return true;
        }
    }
}
