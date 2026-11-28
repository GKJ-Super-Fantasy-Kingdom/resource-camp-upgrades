# Build and verification

The project defaults to the installed Steam game and the offline BepInEx 5.4.2305 portfolio profile. Supply `-p:GameDir=...` and `-p:ProfileDir=...` to build against equivalent locations. The profile directory contains `BepInEx/core`.

```powershell
dotnet build ResourceCampUpgrades.csproj -c Release
dotnet run --project checks/CampChecks.csproj -c Release
pwsh -NoProfile -File checks/Test-NativeBindings.ps1
python package.py
```

The installed Steam build was 0.8.070 (Steam build 26958097). The game assembly SHA-256 was `B17E8A5530632393B24F582350366ED55475F34FFB197B0B394EA179480354C5`. The plugin checks the corresponding assembly MVID before patching.

## World sites

The Human and Undead scene references point from each `BuildingWorldCamp` to a `BuildingResourceWorld` prefab. The winning native guard path constructs that prefab. Old checkpoints restore it from the native building list. The guarded placeholders keep their original interactions.

| Scene | Guarded object | Production prefab | Native resource slot | Capacity |
| --- | --- | --- | --- | ---: |
| Human | OutsideFarm | HumanFarmOutside | Wheat | 5 |
| Human | OutsideWood | HumanLumberyardOutside | Wood | 6 |
| Human | OutsideQuarry | HumanQuarryOutside | Stone | 6 |
| Human | OutsideMine | HumanGoldMineOutside | Gold | 5 |
| Undead | OutsideFarm | UndeadSewageOutside | Wheat (Ooze) | 7 |
| Undead | CampBone | UndeadBoneyardOutside | Wood (Bones) | 5 |
| Undead | OutsideQuarry | UndeadQuarryOutside | Stone | 6 |
| Undead | OutsideMine | UndeadBloodOutside | Gold (Blood) | 5 |

All eight prefabs serialize a base amount of 1. In the native morning scene, `BuildingResourceWorld.Start` loads the stored stock onto a wagon and seeds the next unit. The patch adjusts the cargo amount in `ClickOnMarker` at its single resource amount constructor. It retains the original dispatch conditions, stock debit, seed amount, resource slot and destination. A bonus uses only the room between the native cargo and the camp's capacity. The same live camp instance can apply the bonus once.

The camp's existing variable overlay handles the mouse and controller. The upgrade panel uses the game's message, coin price, Cancel button and selection APIs. The Undead bone camp already has a native world click collider. The mod adds the missing click handler there.

## Checkpoint behavior

`GameDataManager.SaveBuildings` calls `BuildingCity.GetQueue()` on each building when preparing the native game record. Camps have no native queue, so the mod supplies a tagged count of paid tiers after the first purchase. `GameDataManager.LoadBuildings` calls `SetQueue(List<int>)` on each reconstructed site before the site's Unity Start. Missing and invalid tags give the base level of 1. The display is one greater than the paid-tier count used by both 0.1.0 and 0.1.1.

The kingdom and tavern both write with `void SaveManager.Save(string, string, bool)`. The Boolean selects the native backup behavior. The tavern retains each building record when it advances the day and recalculates the checksum. Returning to an older checkpoint restores both its coin balance and tiers.

## Live playtest

On November 28, 2026, the exact 0.1.0 ZIP passed the Human Wheat Camp and Undead Bone Camp scenarios in separate private players. The probe staged the guard outcomes through the native camp callback and advanced the fresh processes through the title Continue and tavern callbacks. Purchases used a virtual mouse on Human and a virtual gamepad on both kingdoms. The gamepad opened the camps from the world map, moved focus between Buy and Cancel, submitted purchases and closed the panels. Captures cover 1× and 1.5× at 1920 × 1080.

Both native saves recorded three paid tiers and the expected remaining wallet. A fresh Continue restored the same run and wallet in each kingdom. The upgraded camp dispatched one wagon with four units, and the unupgraded Quarry dispatched one unit. The copied test seeds already produced a native checksum mismatch on entry, and the Undead seed referenced an item absent from this lineup. The camp checks completed after those messages.

## Version 0.1.1

The Release build, native binding checks, state fixtures, and package verification passed. The live runs on Steam build 0.8.070 used DLL SHA-256 `19aa0c07e1481f4ccbb0feeeefa3f49c0b71a147b841c98bb5485cc684f919b3`.

- Human Wheat Camp and Undead Bone Camp displayed levels 1 through 4 at 1× and 1.5× UI scale. A fresh Continue in each kingdom restored the paid tiers from a 0.1.0 checkpoint.
- The six remaining camp sites shipped their own resources. Each site's upgrades stayed independent before and after a native Save and fresh Continue.
- Human and Undead road wagons credited the receiving storage once per delivery. With ports built, the Gold and Blood Camp runs handed the same cargo from camp wagon to ship to final wagon and settled once at the destination.
- On the copied Human Day 14 save, all 19 gameplay plugins from `Test - Mods` loaded. Virtual controller input opened the Wheat Camp panel and closed it with the tier and wallet intact.
