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

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for new commit subjects and pull request titles. Use a lowercase type with an optional component scope, for example `fix(camps): restore upgrade costs` or `docs: clarify optional compatibility`.

The GitHub **Check PR title** job runs for pull requests into `main` and reruns when the title changes. GitHub can show both runs if the branch head stays the same. Use the latest run to check the current title. During the pilot, the job reports a pass or failure. Branch protection settings are unchanged.

To enable the local commit message check, first inspect `git config --show-origin --get core.hooksPath` and the existing hooks for this checkout. If there is an existing hook setup, review how to integrate the check with it. Otherwise, run this from the repository root with Python 3 available.

```powershell
git config --local core.hooksPath .githooks
```

The hook accepts Git's standard merge subject during an actual merge and permits local autosquash commits with valid target subjects. Finish autosquash before landing the changes. Existing commit subjects and release tags stay intact.
