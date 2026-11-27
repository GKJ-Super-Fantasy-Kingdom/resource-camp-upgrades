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

`GameDataManager.SaveBuildings` calls `BuildingCity.GetQueue()` on each building before hashing the native game record. Camps have no native queue, so the mod supplies a tagged tier only when a tier has been purchased. `GameDataManager.LoadBuildings` calls `SetQueue(List<int>)` on each reconstructed site before the site's Unity Start. Missing and invalid tags resolve to level 0.

The kingdom and tavern both write with `void SaveManager.Save(string, string, bool)`. The Boolean selects the native backup behavior. The tavern retains each building record when it advances the day and recalculates the checksum. Returning to an older checkpoint restores both its coin balance and tiers.

The local checks cover checkpoint record round-trips and native bindings offline. Fresh title-screen Continue, physical controller input, and in-game layout still need live verification in the shared playtest slot.
