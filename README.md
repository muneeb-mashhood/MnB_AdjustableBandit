# Adjustable Bandits

Adjusts how many bandit parties roam the map, how large they are, and how hideouts behave. Built for Bannerlord 1.5.7.

**Guide with every setting, the calculations and a comparison with the base game:** https://muneeb-mashhood.github.io/MnB_AdjustableBandit/ (source: [docs/index.html](docs/index.html))

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3663333289) · [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/10012)

Version 2.1 has the settings screen of 1.3: one block of settings per bandit faction, hideout settings as plain numbers, and the reset from the defaults JSON. Underneath, the mod works with the bandit rules that are already loaded (base game, War Sails, TAOM, The Old Realms or another overhaul) instead of replacing them.

## Defaults

Out of the box the settings hold the base game's own values, so a fresh install plays like the base game. Party size settings are multipliers and start at 1.00; everything else is a plain number that is applied exactly as set.

Because the numbers are applied as set, they also replace the values of an overhaul. If an overhaul uses other numbers and you want to keep them, enter them in the settings.

## Requirements

- Harmony
- MCM (Mod Configuration Menu)
- Load order: below War Sails and below any overhaul. War Sails, TAOM and The Old Realms are declared as optional dependencies, so launchers place them first automatically; for any other overhaul, move this mod below it by hand. The mod warns in-game if another mod's bandit model is loaded after it.

Languages: English, German, Simplified Chinese.

## Settings

**Looters, Bandits, Deserters, Sea Raiders & Pirates**

Each faction has its own block: looters, deserters, desert, steppe, forest and mountain bandits, sea raiders, northern and southern pirates. Every other bandit faction (those of an overhaul, for example) uses the "other bandits" settings.

| Setting | What it does | Default |
|---|---|---|
| Party Size Multiplier | Multiplies the size of newly spawned parties | 1.00 |
| Minimum Number of Parties | Keeps at least this many parties on the map. Works for looters and for factions that own hideouts | 0 |
| Maximum Number of Parties | Caps the number of parties. Parties are never destroyed to enforce it; new ones stop appearing | Looters 270 (300 with War Sails), deserters 50, others 54 (60 with War Sails) |
| Looter Minimum Fill Rate | Share of the missing looter parties spawned each night hour | 7% |
| Bandit Minimum Fill Rate | The same for factions that own hideouts | 10% |
| Bandit Party Size Limit | Troops a bandit party can hold before it counts as oversized and moves slower. Does not cap the size | 20 |

- To have more looters than the game creates on its own, raise the minimum (and the maximum along with it; the minimum never exceeds the maximum).
- Deserters only appear after battles, so their minimum cannot be enforced.
- Pirates are created by War Sails, one per pirate spawn area; their maximum can lower that number but not raise it.
- Creature bands of an overhaul only use the size multiplier.

**Hideouts**

| Setting | Default |
|---|---|
| Initial Hideouts per Faction | 7 (8 with War Sails) |
| Maximum Hideouts per Faction | 9 (10 with War Sails) |
| Minimum Parties to Infest Hideout | 2 |
| Maximum Parties around Hideout | 3 |
| Maximum Parties in Hideout | 3 |
| Maximum Troop Count in First Fight - Factor | 1.0 |
| Maximum Troop Count in Boss Fight - Factor | 1.0 |
| Spawn Percentage in First Fight | 80% |
| Minimum Bandit Troops in Hideout Mission | 10 |
| Maximum Player Troops in Hideout Sneak-In Mission | 40 |
| Maximum Player Troops in Hideout Assault Mission | 15 |

The two fight troop counts are factors because the game raises both caps with your progress (first fight 22 to 33 troops, boss fight 6 to 11); 0 removes the cap. The Small Unit Tactics perk still adds its bonus to the player troop numbers.

### Minimum parties

When a faction has fewer parties than its minimum, the shortfall is handed to the game's own bandit spawner. Looters appear around towns and villages, hideout bandits around their own faction's hideouts, at night and a few at a time, with the gold, food and orders of any normal spawn.

Each night hour (22:00 to 02:00, four hours):

    parties spawned = (minimum - parties on the map) x fill rate

With the default 7% about a quarter of the gap closes per night; 16% closes half, 44% closes 90%, 100% closes it in the first hour. Raise the rate when parties are lost faster than they are replaced.

## When to use which setting

| You want | Set |
|---|---|
| A gentler early game | Looter Party Size Multiplier 0.50, Maximum Number of Looter Parties 100 |
| A dangerous world | Size multipliers 2.00, looter minimum 250 with maximum 300, fill rates 30%, Bandit Party Size Limit 40 |
| More looters than the game creates | Raise the looter minimum (and maximum), fill rate 30% or more |
| Bigger hideout battles | First fight factor 2.5, boss fight factor 2.0, player troops 60 / 30 |
| Fewer bandits for performance | Lower the maximums per faction and Maximum Hideouts per Faction |

## Credits

- Original mod, design and code: Syrus ([Steam](https://steamcommunity.com/profiles/76561197969125530), XT-0xFF on GitHub). Original: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2896450980) · [GitHub](https://github.com/XT-0xFF/MBAdjustableBandits) · [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/6599)
- Continued with the author's permission by Muneeb Mirza: update to the current game version, War Sails and overhaul support, maintenance.
- Sister mod: [Adjustable Leveling](https://github.com/muneeb-mashhood/MnB_AdjustableLeveling)

## Actions (in MCM)

- **Reset settings from defaults JSON**: loads `ModuleData/adjustablebandits.defaults.json` from the mod's folder and applies it. The file is created with the default values the first time the button is used; edit it to keep your own set of defaults.
- **Remove all bandit parties** / **Remove all hideouts**: both ask for confirmation and cannot be undone.
- **Get Party Details**: lists every bandit faction with its party count and sizes, and shows the game's values next to the values in effect.

## Advanced per-faction file

The first time a campaign is loaded, the mod writes one file per profile (Base Game, War Sails, TAOM, The Old Realms) listing every bandit faction it found:

`%USERPROFILE%\Documents\Mount and Blade II Bannerlord\Configs\ModSettings\Global\AdjustableBandits\Factions_<Profile>.json`

It is optional. In it a faction can get its own party size limit (`sizeLimit`), a daily growth (`dailyGrowthPercent`, `growthMaxSize`), be moved to another group (`group`: Looters, HideoutBandits, Deserters, Naval or Creatures), or be left alone entirely (`ignore`). The file is read when a campaign is loaded.

## Logging

- Problems are always written to the log. Routine detail is opt-in: MCM -> Logs -> Enable Logging.
- Log file: `%USERPROFILE%\Documents\Mount and Blade II Bannerlord\Configs\ModLogs\AdjustableBandits.log`

## Upgrading

Settings saved by 1.x and 2.0 are not carried over, because several of them meant something different. Version 2.1 starts with the defaults above.

## Build and Deploy (VS Code)

- Debug task: `.vscode/build-debug.ps1` (restore + build).
- Release task: `.vscode/build-release.ps1` (restore + build, then deploys to your Bannerlord Modules folder).
- Both use Visual Studio's MSBuild when it is installed and fall back to the .NET SDK (`dotnet build`) otherwise.
- Optional env vars in `.env`:
  - `MSBUILD_PATH`: override the MSBuild path.
  - `MOD_ROOT` or `GAME_MODULE_DIR`: override the deploy path for the module.
- `_decompiled/` holds decompiled game and overhaul sources for reference. It is git-ignored and never compiled.

## Steam Workshop

- Update item: `_Workshop/WorkshopUpdate.bat`
- XML files: `_Workshop/WorkshopUpdate.xml`

## Nexus Mods

1. Set the release version in `_Module/SubModule.xml`. The zip is named after it.
2. Close Bannerlord, then run the Release task (`.vscode/build-release.ps1`). It deploys the build to your Bannerlord Modules folder.
3. Run `_Workshop/NexusPack.bat`. It zips the deployed module folder (`GAME_MODULE_DIR` in `.env`) to `_Workshop/AdjustableBandits_v<version>.zip`.
4. Upload that zip to Nexus Mods.

- The zip is made from the deployed module folder, not from the repo, so always run the Release task first and check that folder holds no stray files.
- The zip has no top-level `AdjustableBandits` folder: its root is `SubModule.xml`, `bin` and `ModuleData`.
- Harmony and MCM are not bundled. They are declared as dependencies in `SubModule.xml` and must be listed as requirements on the Nexus page.

## Notes

- Workshop-installed mods are stored in `steamapps/workshop/content/261550/<itemId>`, not in the game Modules folder.
- If testing the Workshop version, temporarily move your local module out of `Bannerlord/Modules`.
