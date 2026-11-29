# Contributing to Resource Camp Upgrades

## Report a Bug

Include the mod version, game build, kingdom, input method, related mods and steps to reproduce the issue. Share a sanitized log excerpt when useful.

## Build and Test

Use the .NET SDK, Python 3, a reviewed Super Fantasy Kingdom build, and a BepInEx 5 profile. Set both paths in the PowerShell session that runs the build and packaging recipe.

~~~powershell
$env:GameDir = 'C:/path/to/Super Fantasy Kingdom'
$env:ProfileDir = 'C:/path/to/BepInEx profile'
dotnet build ResourceCampUpgrades.csproj -c Release
python package.py
~~~

Use the game directory containing `Super Fantasy Kingdom_Data/Managed` and the profile directory containing `BepInEx/core`. Individual builds accept `-p:GameDir=…` and `-p:ProfileDir=…`. Install any Python dependencies required by the package recipe. See the [test directory](tests) for this mod’s checks. Live playtests use a reviewed private player and copied saves.

## Submit a Change

Keep the changes focused, record the checks you ran, and update both README guides for affected behavior. Keep private notes, saves, logs, and generated packages outside Git.

## Commit Messages

Use Conventional Commits, for example `fix(ui): restore selection after closing the panel`.
