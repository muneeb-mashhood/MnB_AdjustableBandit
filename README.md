# Adjustable Bandits

Adjusts how many bandit parties roam the map, how large they are, how they grow over time, and how hideouts behave. Built for Bannerlord 1.5.7.

The mod sits on top of whatever bandit rules are already loaded and only adjusts them:

- **Base game**: the standard looters, deserters and regional bandit factions.
- **War Sails**: the above plus pirates, with the naval rules left intact.
- **TAOM** and **The Old Realms**: the overhaul's own bandit factions and its own values.
- **Any other overhaul**: its bandit factions are picked up automatically from the running campaign.

## Defaults change nothing

Every setting starts neutral. Multipliers are x1.00 and hard values are 0, which means "use the game's value". A fresh install therefore plays exactly like the base game, or exactly like the overhaul you run. You only get a difference where you move a slider.

Settings are stored separately per profile (Base Game, War Sails, TAOM, The Old Realms), so values you tune for one never carry over to another.

## Requirements

- Harmony
- MCM (Mod Configuration Menu)
- Load order: below War Sails and below any overhaul. War Sails, TAOM and The Old Realms are declared as optional dependencies, so launchers place them first automatically; for any other overhaul, move this mod below it by hand. The mod warns in-game if another mod's bandit model is loaded after it.

Languages: English, German, Simplified Chinese.

## Settings

Bandit factions are sorted into groups by the game's own flags, not by name.

| Group | Who is in it | What you can adjust |
|---|---|---|
| Looters | Looter-type factions the game spawns near towns and villages | Party size, party count, minimum parties, daily growth |
| Hideout Bandits | Every faction that owns hideouts | Party size, minimum parties per faction, daily growth |
| Deserters | Deserters formed after battles | Party size, maximum party count |
| Pirates | Naval bandits (War Sails) | Crew size |
| Creatures and Special Bands | Bands an overhaul spawns with its own rules (for example TAOM spiders and trolls) | Band size |

**General**

- *Bandit Party Size Limit*: the number of troops a bandit party can hold before it counts as oversized and moves slower. 0 uses the game's value (20 in the base game); any other number replaces it. It can also be set per faction as `sizeLimit` in the override file.
- *Bandit Party Size Limit Multiplier*: multiplies that limit (the game's or the one you set).
- *Size Limit Follows Party Size Multiplier*: raises each party's limit along with its group's size multiplier, so enlarged parties are not slowed.

**Hideouts**

- Multipliers: maximum hideouts per faction, parties around a hideout, parties inside a hideout, first fight troop cap, boss fight troop cap.
- Hard values (0 = game value): initial hideouts per faction, parties needed to infest a hideout, first fight share, minimum bandits in the mission, and the minimum and maximum player troops for sneak-in and for assault.

### Minimum parties

When a faction has fewer parties than its minimum, the shortfall is handed to the game's own bandit spawner. Looters appear around towns and villages, hideout bandits around their own faction's hideouts, at night and a few at a time, with the gold, food and orders of any normal spawn. Overhaul changes to the spawner apply as well.

### Daily growth

With growth switched on, every living party of that group grows a little each day. The daily amount is random around the rate you set, troops are added in the proportions of the faction's own party template, and growth stops at the group's *Growth Maximum Size*. A party nobody hunts ends up at that size; a defeated party is replaced by a new, small one.

The growth maximum defaults to 0, which means the party size limit (20 in the base game, times the size limit multiplier). Set a number to let parties grow to any size you like. Parties above their size limit move slower, so raise the size limit multiplier as well if large parties should keep their speed.

### Base game reference values

| Value | Base game 1.5.7 |
|---|---|
| Initial / maximum hideouts per faction | 7 / 9 (8 / 10 with War Sails) |
| Parties needed to infest a hideout | 2 |
| Parties inside / around a hideout | 3 / 3 |
| Looter party cap | 270 minus deserter parties (300 with War Sails) |
| Deserter party cap | 50 |
| Bandit party size limit | 20 |
| First fight troop cap | 22 to 33, rising with player progress |
| Boss fight troop cap | 6 to 11, rising with player progress |
| First fight share | 80% |
| Minimum bandits in hideout mission | 10 |
| Player troops, sneak-in | 25 to 40 |
| Player troops, assault | 8 to 15 |

## Per-faction overrides

The first time a campaign is loaded, the mod writes one file per profile listing every bandit faction it found:

`%USERPROFILE%\Documents\Mount and Blade II Bannerlord\Configs\ModSettings\Global\AdjustableBandits\Factions_<Profile>.json`

Each faction can override its group's values (`sizeMultiplier`, `countMultiplier`, `minParties`, `dailyGrowthPercent`, `growthMaxSize`, `sizeLimit`), be moved to another group (`group`), or be left alone entirely (`ignore`). A `null` value means "use the group setting". The file is read when a campaign is loaded.

## Actions (in MCM)

- **Get Party Details**: lists every bandit faction with its group, party count and sizes, and shows the game's values next to the values in effect.
- **Remove all bandit parties** / **Remove all hideouts**: both ask for confirmation and cannot be undone.
- **Reset all settings to defaults**: sets every setting of the active profile back to its neutral default and saves. Reopen the mod options to see the refreshed values. The per-faction override file is left alone.

## Logging

- Problems are always written to the log. Routine detail is opt-in: MCM -> Logs -> Enable Logging.
- Log file: `%USERPROFILE%\Documents\Mount and Blade II Bannerlord\Configs\ModLogs\AdjustableBandits.log`

## Upgrading from 1.x

Version 2 uses new settings with a different meaning, so 1.x settings are not carried over. Everything starts at the neutral defaults.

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

## Notes

- Workshop-installed mods are stored in `steamapps/workshop/content/261550/<itemId>`, not in the game Modules folder.
- If testing the Workshop version, temporarily move your local module out of `Bannerlord/Modules`.
