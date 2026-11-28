using System;
using System.Collections.Generic;

namespace ResourceCampUpgrades
{
    internal sealed class UpgradeState
    {
        internal const int Maximum = 3;
        internal const int MaxCampLevel = Maximum + 1;
        private const int QueueMarker = 0x52435501;
        private static readonly int[] Prices = { 8, 16, 32 };
        private bool shipped;

        internal int Level { get; private set; }
        internal int CampLevel => Level + 1;

        internal static int Price(int level) => level >= 0 && level < Maximum ? Prices[level] : 0;
        internal static int Payout(int level) => 1 + Math.Max(0, Math.Min(level, Maximum));

        internal bool TryBuy(int quotedLevel, int coins, bool unlocked, out int remainingCoins)
        {
            remainingCoins = coins;
            int cost = Price(quotedLevel);
            if (!unlocked || quotedLevel != Level || cost == 0 || coins < cost)
                return false;

            remainingCoins = coins - cost;
            Level++;
            return true;
        }

        internal List<int> Save() => Level == 0 ? null : new List<int> { QueueMarker, Level };

        internal void Restore(List<int> queue)
        {
            Level = queue != null && queue.Count == 2 && queue[0] == QueueMarker &&
                queue[1] > 0 && queue[1] <= Maximum ? queue[1] : 0;
        }

        internal int Shipment(int nativeAmount, int capacity)
        {
            if (shipped || nativeAmount <= 0)
                return nativeAmount;

            shipped = true;
            int extra = nativeAmount < capacity ? Math.Min(Level, capacity - nativeAmount) : 0;
            return nativeAmount + extra;
        }
    }
}
