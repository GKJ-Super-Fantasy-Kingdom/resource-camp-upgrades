# Resource Camp Upgrades

Upgrade unlocked resource camps for larger morning shipments in the Human and Undead kingdoms.

## Features

- Upgrade each camp independently from level 1 to level 4. The three upgrades cost **8**, **16**, and **32** coins.
- See the current shipment, the next shipment, and the price before buying. At level 4, the panel shows **Max level**.
- Keep purchased tiers through native Save and Continue. Each camp still ships its own resource on the game's normal schedule and delivery route.

| Camp level | Morning shipment | Next cost |
| --- | ---: | ---: |
| 1 | 1 | 8 coins |
| 2 | 2 | 16 coins |
| 3 | 3 | 32 coins |
| 4 | 4 | Max level |

| Human camp | Undead camp | Guard |
| --- | --- | --- |
| Wheat Camp | Ooze Camp | Squid |
| Wood Camp (Lumberyard) | Bone Camp (Boneyard) | Caterpillar |
| Stone Camp (Quarry) | Stone Camp (Quarry) | Hydra |
| Gold Camp | Blood Camp | Dragon |

## How to Use

1. Defeat the monster guarding the camp to unlock it.
2. Open the camp with the mouse or the controller's world cursor.
3. Confirm the displayed coin price. The upgrade applies to that camp's next morning shipment.

## Screenshots

**Human Wheat Camp**

![Human Wheat Camp at level 1, with an eight-coin upgrade from one to two wheat](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/resource-camp-upgrades/v0.1.1/docs/screenshots/wheat-camp-upgrade.png)

**Undead Bone Camp**

![Undead Bone Camp at level 4, showing the four-bone morning shipment](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/resource-camp-upgrades/v0.1.1/docs/screenshots/bone-camp-max-level.png)

## Compatibility

- Verified on Super Fantasy Kingdom Steam build **0.8.070** with BepInEx **5.4.2305**. The mod checks the game assembly on startup and disables its patches on unverified builds.
- Tested all camp sites in both kingdoms, including wagon-to-ship deliveries from the Gold and Blood Camps. The Wheat Camp panel also passed a combined smoke test with 19 gameplay plugins loaded, including [Production Bottlenecks](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ProductionBottlenecks/), [Hold the Line](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/HoldTheLine/), and [Daily Caravan](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/DailyCaravan/).
- Saves without camp upgrade data start at level 1. Saves from 0.1.0 retain their purchased tiers. A kingdom checkpoint written after removing the mod can lose the stored tiers.

## Installation

1. Choose **Install with App** on the [Thunderstore listing](https://thunderstore.io/c/super-fantasy-kingdom/p/GKJ/ResourceCampUpgrades/) and select your **Super Fantasy Kingdom** profile.
2. If prompted, install [BepInExPack](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/BepInExPack/) and [HideManagerGameObject_Config](https://thunderstore.io/c/super-fantasy-kingdom/p/BepInEx/HideManagerGameObject_Config/).
3. Choose **Modded**, load your kingdom, and open an unlocked resource camp.

[Verification notes](https://github.com/GKJ-Super-Fantasy-Kingdom/resource-camp-upgrades/blob/v0.1.1/docs/verification.md) · [Support GKJ Games on Ko-fi](https://ko-fi.com/gkj_games)
