using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.ModuleManager;

namespace AdjustableBandits
{
	/// <summary>
	/// Which game the mod is sitting on top of. Picked once from the active module list.
	/// The profile only decides where settings are stored and how they are labelled; the bandit factions
	/// themselves are always read from the running campaign, so an overhaul without a profile of its own
	/// still works (it uses the base game profile).
	/// </summary>
	internal static class BanditProfile
	{
		private static bool resolved;
		private static string id = "Vanilla";
		private static string displayName = "Base Game";
		private static HashSet<string> activeModules = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public static string Id { get { Resolve(); return id; } }
		public static string DisplayName { get { Resolve(); return displayName; } }

		public static bool IsModuleActive(string moduleId)
		{
			Resolve();
			return activeModules.Contains(moduleId);
		}

		private static void Resolve()
		{
			if (resolved)
				return;

			// The module manager is not ready during the first moments of start-up, while the engine's own
			// list is. Try both, and if neither answers yet do not remember the result: ask again next time.
			var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				var modules = ModuleHelper.GetActiveModules();
				if (modules != null)
					found.UnionWith(modules.Where(m => m != null && m.Id != null).Select(m => m.Id));
			}
			catch
			{
				// Not ready yet; the engine list below covers this case.
			}

			if (found.Count == 0)
			{
				try
				{
					var names = TaleWorlds.Engine.Utilities.GetModulesNames();
					if (names != null)
						found.UnionWith(names.Where(n => !string.IsNullOrWhiteSpace(n)));
				}
				catch
				{
					// Not ready either.
				}
			}

			if (found.Count == 0)
				return;

			activeModules = found;
			resolved = true;

			if (activeModules.Contains("TAOM"))
			{
				id = "TAOM";
				displayName = "TAOM";
			}
			else if (activeModules.Any(m => m.StartsWith("TOR_", StringComparison.OrdinalIgnoreCase)))
			{
				id = "TOR";
				displayName = "The Old Realms";
			}
			else if (activeModules.Contains("NavalDLC"))
			{
				id = "WarSails";
				displayName = "War Sails";
			}

			AdjustableBandits.LogInfo($"profile: '{id}' selected.");
		}
	}
}
