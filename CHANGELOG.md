# Changelog

## 2.0.0.0 - 2026-12-04
Rebuilt for Bannerlord 1.5.7. Settings from 1.x are not carried over.

- The mod now builds on the bandit rules loaded before it (base game, War Sails, TAOM, The Old Realms or another overhaul) instead of replacing them.
- All defaults are neutral: a fresh install plays exactly like the game or overhaul underneath.
- Settings are multipliers of the game's values, or hard values where 0 means "use the game's value".
- Settings are stored per profile (Base Game, War Sails, TAOM, The Old Realms).
- Bandit factions are detected from the running campaign and sorted into groups by game flags; no faction names are hardcoded.
- Added a per-faction override file, written per profile on first campaign load.
- Minimum parties are spawned through the game's own bandit spawner, so they appear where and how normal spawns do. Available for looters and hideout bandits.
- Added daily growth: living parties grow by a random amount each day up to the party size limit.
- The bandit party size limit is now a multiplier, with an option to follow the party size multiplier.
- Player troop limits for hideouts now have separate minimum and maximum settings for sneak-in and assault.
- Removed the per-faction maximum party count that destroyed parties after they spawned. Counts are controlled through the game's own limits.
- Removed the defaults JSON and its reset button; MCM's own reset restores the neutral defaults.
- The project is SDK-style and builds with Visual Studio's MSBuild or `dotnet build`. Harmony and MCM are no longer copied into the module.
- German and Simplified Chinese translations rewritten for all texts. The previous files did not load: the German file was mis-encoded and the Chinese file was invalid XML registered under a language id the game does not use. Chinese now lives in `Languages/CNs` under the game's own id.
- SubModule.xml now declares War Sails, TAOM and The Old Realms as optional dependencies in the block the game's launcher reads, so they load before this mod when present.

## 1.3.3.1 - 2026-07-25
- Fixed MCM reset-from-JSON persistence so settings are saved reliably to the global settings file.
- Increased minimum player troop count for both hideout Sneak-In and Assault flows to 25 to match in-game requirements.
- Updated hideout player troop defaults in code and defaults JSON (Sneak-In: 25, Assault: 25).

## 1.3.3.0 - 2026-06-07
- Added compatibility for The Old Realms (TOR) bandit parties.
- Improved bandit classification to detect category from clan id, culture id, and default party template id.
- Added TOR greenskin bandit handling (`greenskin_bandits` / `greenskin_bandit`) so party scaling and limits apply correctly.
- Kept existing Adjustable Bandits settings behavior intact while extending support to TOR-specific bandit data.

## 1.3.2.0 - 2026-02-14
- Split hideout player troop cap into separate settings for Sneak-In and Assault missions.
- Updated hideout mission limits to enforce mission-specific minimums (Sneak-In: 20, Assault: 8) with max 100.
- Added backward-compatible defaults loading so legacy single hideout troop cap values migrate into both new settings.
- Completed MCM localization key coverage and cleanup for English and German, including key ordering to match MCM display sequence.
- Added Simplified Chinese localization under `ModuleData/Languages/CN` with language metadata and key parity.

## 1.3.1.0 - 2026-02-13
- Added grouped JSON defaults support (`ModuleData/adjustablebandits.defaults.json`) and MCM "Reset from JSON" action.
- Added guarded first-run auto-migration: when settings match legacy built-in defaults (e.g., minimum party counts of 150), JSON defaults are auto-applied.
- Reset applies defaults only when the button is clicked and saves immediately.
- Added guidance to reopen MCM after reset to view refreshed values.
- Added minimum party enforcement behavior and expanded separate pirate controls (Sea Raider, Northern Pirate, Southern Pirate).
- Improved bandit spawn/party handling and patch robustness.
- Cleaned unused/orphan files and reorganized source into simple folders (`Core`, `Config`, `Models`, `Behaviors`, `Utilities`).

## 1.2.8.3 - 2026-02-11
- Logging is now opt-in via MCM (default off).
