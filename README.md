# Resource Camp Upgrades

Open a resource camp after defeating its guard to upgrade its morning shipment. Each camp starts at level 1. Buy the three upgrades in order for **8**, **16**, and **32** coins.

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

Open the unlocked camp with the mouse or the controller's normal world cursor and confirm the coin price. The upgrade applies on the camp's next native wagon shipment. Each purchase affects that camp only. The game still decides when a shipment occurs, what resource it carries, and how the wagon reaches the kingdom.

Purchased tiers travel in the camp's native building record across nights and Continue. Saves without camp upgrade data start at level 1. Upgrading from 0.1.0 retains purchased tiers. A checkpoint written in the kingdom after removing the mod can lose the tiers because the unmodded camp does not write tier data.

## Screenshots

**Human Wheat Camp**

![Human Wheat Camp at level 1, with an eight-coin upgrade from one to two wheat](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/resource-camp-upgrades/v0.1.1/docs/screenshots/wheat-camp-upgrade.png)

**Undead Bone Camp**

![Undead Bone Camp at level 4, showing the four-bone morning shipment](https://raw.githubusercontent.com/GKJ-Super-Fantasy-Kingdom/resource-camp-upgrades/v0.1.1/docs/screenshots/bone-camp-max-level.png)

## Compatibility

Tested on Super Fantasy Kingdom Steam build **0.8.070** with BepInEx **5.4.2305**. The mod checks the game assembly on startup and disables its patches on unverified builds.

Live checks covered the four camp sites in each kingdom, Save and Continue, mouse and controller input using virtual devices, and wagon delivery. Gold and Blood Camp were also checked on the route through a built port. The Wheat Camp panel opened with the full GKJ `Test - Mods` lineup enabled.
