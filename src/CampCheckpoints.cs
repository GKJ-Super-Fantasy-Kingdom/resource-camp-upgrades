using System;
using System.Collections.Generic;
using HarmonyLib;
using SuperFantasyKingdom.Buildings;

namespace ResourceCampUpgrades
{
    // The native building record's queue is unused on these prefabs. Using a tagged
    // pair here lets the native checksum, backup and tavern writer carry the tier.
    [HarmonyPatch(typeof(BuildingCity), nameof(BuildingCity.GetQueue), new Type[] { })]
    internal static class WriteCampTier
    {
        private static void Postfix(BuildingCity __instance, ref List<int> __result)
        {
            if (__result == null && __instance is BuildingResourceWorld site && Camps.IsCamp(site))
                __result = Camps.State(site).Save();
        }
    }

    [HarmonyPatch(typeof(BuildingResource), nameof(BuildingResource.SetQueue), typeof(List<int>))]
    internal static class ReadCampTier
    {
        private static void Postfix(BuildingResource __instance, List<int> queue)
        {
            if (__instance is BuildingResourceWorld site && Camps.IsCamp(site))
                Camps.State(site).Restore(queue);
        }
    }
}
