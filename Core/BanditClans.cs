using Helpers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace AdjustableBandits
{
	internal enum BanditGroup
	{
		/// <summary>Not a bandit faction, or excluded through the override file.</summary>
		None,
		Looters,
		HideoutBandits,
		Deserters,
		Naval,
		Creatures
	}

	/// <summary>The values in effect for one bandit faction: its group's settings with any per-faction override applied.</summary>
	internal struct ClanTuning
	{
		public BanditGroup Group;
		public float SizeMultiplier;
		public int MinParties;
		/// <summary>Maximum number of parties; -1 where the mod does not limit the faction.</summary>
		public int MaxParties;
		public float DailyGrowth;
		/// <summary>Size at which growth stops; 0 means the party size limit.</summary>
		public int GrowthMaxSize;
		/// <summary>Party size limit in troops; 0 means the game's own limit.</summary>
		public int SizeLimit;

		public static readonly ClanTuning Neutral = new ClanTuning
		{
			Group = BanditGroup.None,
			SizeMultiplier = 1f,
			MinParties = 0,
			MaxParties = -1,
			DailyGrowth = 0f
		};
	}

	/// <summary>
	/// Sorts the campaign's bandit factions into groups by the same flags the game uses, and resolves the
	/// settings for each. No faction ids are hardcoded except the two the game itself hardcodes
	/// ("looters" and "deserters").
	/// </summary>
	internal static class BanditClans
	{
		private const string DeserterClanId = "deserters";
		private const string LooterClanId = "looters";

		private sealed class ClanOverride
		{
			public BanditGroup? Group;
			public bool Ignore;
			public float? DailyGrowthPercent;
			public int? GrowthMaxSize;
			public int? SizeLimit;
		}

		private static Dictionary<string, ClanOverride> overrides = new Dictionary<string, ClanOverride>(StringComparer.OrdinalIgnoreCase);

		public static string OverrideFilePath => Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
			"Mount and Blade II Bannerlord",
			"Configs",
			"ModSettings",
			"Global",
			"AdjustableBandits",
			"Factions_" + BanditProfile.Id + ".json");

		public static Clan GetClan(MobileParty party)
		{
			if (party == null)
				return null;
			return party.ActualClan ?? party.MapFaction as Clan;
		}

		/// <summary>Group by game flags only, ignoring the override file.</summary>
		public static BanditGroup ClassifyByFlags(Clan clan)
		{
			if (clan == null || !clan.IsBanditFaction)
				return BanditGroup.None;
			if (clan.StringId == DeserterClanId)
				return BanditGroup.Deserters;
			if (clan.HasNavalNavigationCapability)
				return BanditGroup.Naval;
			if (clan.Culture != null && clan.Culture.CanHaveSettlement)
				return BanditGroup.HideoutBandits;
			if (!FactionHelper.IsLooterFaction(clan))
				return BanditGroup.Creatures;
			if (clan.StringId == LooterClanId)
				return BanditGroup.Looters;

			// A looter-type faction that the game or overhaul gives no looter slots is spawned by the
			// overhaul's own rules (TAOM spiders and trolls, for example).
			return AdjustableBanditsDensityModel.GetBaseLooterCap(clan) > 0 ? BanditGroup.Looters : BanditGroup.Creatures;
		}

		/// <summary>The group in effect: the override file's, else the one detected from game flags. None when ignored.</summary>
		public static BanditGroup GetGroup(Clan clan)
		{
			if (clan == null || !clan.IsBanditFaction)
				return BanditGroup.None;
			if (clan.StringId != null && overrides.TryGetValue(clan.StringId, out var clanOverride))
			{
				if (clanOverride.Ignore)
					return BanditGroup.None;
				if (clanOverride.Group.HasValue)
					return clanOverride.Group.Value;
			}
			return ClassifyByFlags(clan);
		}

		public static ClanTuning GetTuning(Clan clan)
		{
			var tuning = ClanTuning.Neutral;
			if (clan == null || !clan.IsBanditFaction)
				return tuning;

			ClanOverride clanOverride = null;
			if (clan.StringId != null)
				overrides.TryGetValue(clan.StringId, out clanOverride);
			if (clanOverride != null && clanOverride.Ignore)
				return tuning;

			var settings = AdjustableBandits.GetSettings();
			tuning.Group = clanOverride?.Group ?? ClassifyByFlags(clan);

			// The settings screen has one block per faction of the base game and War Sails; every other
			// bandit faction (an overhaul's, for example) uses the "other bandits" values.
			switch ((clan.StringId ?? "").ToLowerInvariant())
			{
				case LooterClanId:
					Set(ref tuning, settings.LooterMultiplier, settings.NumberOfMinimumLooterParties, settings.NumberOfMaximumLooterParties);
					break;
				case DeserterClanId:
					Set(ref tuning, settings.DeserterMultiplier, settings.NumberOfMinimumDeserterParties, settings.NumberOfMaximumDeserterParties);
					break;
				case "desert_bandits":
					Set(ref tuning, settings.DesertBanditMultiplier, settings.NumberOfMinimumDesertBanditParties, settings.NumberOfMaximumDesertBanditParties);
					break;
				case "steppe_bandits":
					Set(ref tuning, settings.SteppeBanditMultiplier, settings.NumberOfMinimumSteppeBanditParties, settings.NumberOfMaximumSteppeBanditParties);
					break;
				case "forest_bandits":
					Set(ref tuning, settings.ForestBanditMultiplier, settings.NumberOfMinimumForestBanditParties, settings.NumberOfMaximumForestBanditParties);
					break;
				case "mountain_bandits":
					Set(ref tuning, settings.MountainBanditMultiplier, settings.NumberOfMinimumMountainBanditParties, settings.NumberOfMaximumMountainBanditParties);
					break;
				case "sea_raiders":
					Set(ref tuning, settings.SeaRaiderMultiplier, settings.NumberOfMinimumSeaRaiderParties, settings.NumberOfMaximumSeaRaiderParties);
					break;
				case "northern_pirates":
					Set(ref tuning, settings.NorthernPirateMultiplier, settings.NumberOfMinimumNorthernPirateParties, settings.NumberOfMaximumNorthernPirateParties);
					break;
				case "southern_pirates":
					Set(ref tuning, settings.SouthernPirateMultiplier, settings.NumberOfMinimumSouthernPirateParties, settings.NumberOfMaximumSouthernPirateParties);
					break;
				default:
					Set(ref tuning, settings.BanditMultiplier, 0, settings.NumberOfMaximumBanditParties);
					break;
			}

			// Creatures of an overhaul are spawned by that overhaul's own rules; only their size is adjusted.
			if (tuning.Group == BanditGroup.Creatures)
				tuning.MaxParties = -1;
			else
				tuning.SizeLimit = settings.BanditPartySizeLimit;

			if (clanOverride != null)
			{
				if (clanOverride.DailyGrowthPercent.HasValue)
					tuning.DailyGrowth = clanOverride.DailyGrowthPercent.Value / 100f;
				if (clanOverride.SizeLimit.HasValue)
					tuning.SizeLimit = clanOverride.SizeLimit.Value;
				if (clanOverride.GrowthMaxSize.HasValue)
					tuning.GrowthMaxSize = clanOverride.GrowthMaxSize.Value;
			}

			tuning.SizeMultiplier = Clamp(tuning.SizeMultiplier, 0.01f, 100f, 1f);

			tuning.DailyGrowth = Clamp(tuning.DailyGrowth, 0f, 1f, 0f);
			if (tuning.MinParties < 0)
				tuning.MinParties = 0;
			if (tuning.SizeLimit < 0)
				tuning.SizeLimit = 0;
			if (tuning.GrowthMaxSize < 0)
				tuning.GrowthMaxSize = 0;

			// These groups are created by rules that a forced spawn or steady growth would falsify.
			if (tuning.Group != BanditGroup.Looters && tuning.Group != BanditGroup.HideoutBandits)
			{
				tuning.MinParties = 0;
				tuning.DailyGrowth = 0f;
				tuning.GrowthMaxSize = 0;
			}
			if (tuning.MaxParties >= 0 && tuning.MinParties > tuning.MaxParties)
				tuning.MinParties = tuning.MaxParties;
			return tuning;
		}

		private static void Set(ref ClanTuning tuning, float sizeMultiplier, int minParties, int maxParties)
		{
			tuning.SizeMultiplier = sizeMultiplier;
			tuning.MinParties = minParties;
			tuning.MaxParties = maxParties < 0 ? 0 : maxParties;
		}

		private static float Clamp(float value, float min, float max, float fallback)
		{
			if (float.IsNaN(value) || float.IsInfinity(value))
				return fallback;
			return value < min ? min : (value > max ? max : value);
		}

		/// <summary>
		/// Reads the per-faction override file of the active profile and adds an entry for every bandit
		/// faction of the running campaign that is not listed yet. Existing entries are never changed.
		/// </summary>
		public static void LoadOverrides()
		{
			overrides = new Dictionary<string, ClanOverride>(StringComparer.OrdinalIgnoreCase);
			var path = OverrideFilePath;
			JObject root = null;

			try
			{
				if (File.Exists(path))
					root = JObject.Parse(File.ReadAllText(path));
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"factions: '{path}' could not be read and is ignored until it is fixed: {exc.Message}");
				return;
			}

			var isNewFile = root == null;
			if (root == null)
				root = new JObject();

			var factions = root["factions"] as JObject;
			if (factions == null)
			{
				factions = new JObject();
				root["factions"] = factions;
			}

			foreach (var property in factions.Properties())
			{
				var entry = property.Value as JObject;
				if (entry == null)
					continue;
				try
				{
					overrides[property.Name] = ReadOverride(entry);
				}
				catch (Exception exc)
				{
					AdjustableBandits.LogError($"factions: entry '{property.Name}' in '{path}' is invalid and ignored: {exc.Message}");
				}
			}

			var added = false;
			foreach (var clan in Clan.BanditFactions)
			{
				if (clan?.StringId == null || factions.Property(clan.StringId, StringComparison.OrdinalIgnoreCase) != null)
					continue;
				factions[clan.StringId] = new JObject
				{
					["name"] = clan.Name?.ToString() ?? clan.StringId,
					["detectedGroup"] = ClassifyByFlags(clan).ToString(),
					["group"] = null,
					["ignore"] = false,
					["dailyGrowthPercent"] = null,
					["growthMaxSize"] = null,
					["sizeLimit"] = null
				};
				added = true;
			}

			if (!added && !isNewFile)
				return;

			try
			{
				root["_help"] = "Advanced, optional. One entry per bandit faction of this profile; size multiplier, minimum and maximum parties are set in the mod options. " +
					"group: Looters, HideoutBandits, Deserters, Naval or Creatures (null = detected automatically). " +
					"ignore: true makes the mod leave that faction's parties alone. " +
					"dailyGrowthPercent (null = no growth) and growthMaxSize (0 = party size limit) only apply to Looters and HideoutBandits. " +
					"sizeLimit is the party size limit in troops for that faction (null = the limit from the mod options). " +
					"Changes are read when a campaign is loaded.";
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				File.WriteAllText(path, root.ToString(Formatting.Indented));
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"factions: '{path}' could not be written: {exc.Message}");
			}
		}

		private static ClanOverride ReadOverride(JObject entry)
		{
			var result = new ClanOverride
			{
				Ignore = entry.Value<bool?>("ignore") ?? false,
				DailyGrowthPercent = entry.Value<float?>("dailyGrowthPercent"),
				GrowthMaxSize = entry.Value<int?>("growthMaxSize"),
				SizeLimit = entry.Value<int?>("sizeLimit")
			};

			var group = entry.Value<string>("group");
			if (!string.IsNullOrWhiteSpace(group))
			{
				if (Enum.TryParse(group.Trim(), true, out BanditGroup parsed) && parsed != BanditGroup.None)
					result.Group = parsed;
				else
					throw new FormatException($"unknown group '{group}'");
			}
			return result;
		}
	}
}
