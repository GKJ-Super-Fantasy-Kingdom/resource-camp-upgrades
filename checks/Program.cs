using System;
using System.Collections.Generic;
using System.Text.Json;
using ResourceCampUpgrades;

static void Check(bool condition, string description)
{
    if (!condition)
        throw new InvalidOperationException(description);
}

var camp = new UpgradeState();
var other = new UpgradeState();
Check(!camp.TryBuy(0, 56, false, out var balance) && balance == 56 && camp.Level == 0,
    "The guard gate rejects a purchase with exact total funds.");
Check(!camp.TryBuy(0, 7, true, out balance) && balance == 7 && camp.Level == 0,
    "Insufficient funds leave the tier and coin balance intact.");
Check(camp.CampLevel == 1 && camp.Save() == null && camp.Shipment(1, 5) == 1,
    "An old site shows level 1 and has the native payout and no tag.");

int coins = 56;
int[] costs = { 8, 16, 32 };
for (int quoted = 0; quoted < costs.Length; quoted++)
{
    int before = coins;
    Check(UpgradeState.Price(quoted) == costs[quoted] && UpgradeState.Payout(quoted) == quoted + 1,
        "The displayed quote agrees with balance.");
    Check(!camp.TryBuy(quoted + 1, before, true, out balance) && balance == before,
        "A skipped tier is rejected.");
    Check(camp.TryBuy(quoted, before, true, out coins) && coins == before - costs[quoted],
        "A purchase debits its own tier price.");
    Check(!camp.TryBuy(quoted, coins, true, out balance) && balance == coins && camp.Level == quoted + 1,
        "A stale native button callback cannot debit a second time.");

    string checkpoint = JsonSerializer.Serialize(new BuildingRecord { queue = camp.Save(), coins = coins });
    BuildingRecord continued = JsonSerializer.Deserialize<BuildingRecord>(checkpoint);
    var rebuilt = new UpgradeState();
    rebuilt.Restore(continued.queue);
    Check(rebuilt.Level == camp.Level && rebuilt.CampLevel == quoted + 2 && continued.coins == coins,
        "Continue reconstructs the paid tier, displayed level and coins.");
    Check(rebuilt.Shipment(0, 5) == 0, "An empty camp cannot create a shipment.");
    Check(rebuilt.Shipment(1, 5) == quoted + 2, "The first native shipment receives the bonus.");
    rebuilt.Restore(continued.queue);
    Check(rebuilt.Shipment(1, 5) == 1, "Restoring twice or replaying dispatch on one live site cannot repeat the bonus.");
}

Check(camp.CampLevel == 4 && camp.CampLevel == UpgradeState.MaxCampLevel &&
    coins == 0 && !camp.TryBuy(3, 100, true, out balance) && balance == 100,
    "Max level consumes no more coins.");
Check(other.Level == 0 && other.Shipment(1, 5) == 1, "A different site is independent.");
var capped = new UpgradeState();
capped.Restore(camp.Save());
Check(capped.Shipment(4, 5) == 5, "Bonus respects remaining shipment capacity.");
var oversized = new UpgradeState();
oversized.Restore(camp.Save());
Check(oversized.Shipment(7, 5) == 7, "Existing native stock is preserved.");
var run = new UpgradeState();
var savedTier = camp.Save();
run.Restore(savedTier);
run.Restore(new List<int> { savedTier[0], 4 });
Check(run.Level == 0, "Invalid checkpoint tier loads at base.");
run.Restore(savedTier);
run.Restore(null);
Check(run.Level == 0, "An older record restores base even after reading an upgraded record.");
Console.WriteLine("PASS: costs, guards, stale callbacks, independence, checkpoint round-trips, capacity, and replay.");

sealed class BuildingRecord
{
    public List<int> queue { get; set; }
    public int coins { get; set; }
}
