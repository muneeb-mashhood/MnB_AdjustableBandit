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
		public float CountMultiplier;
		public int MinParties;
		public float DailyGrowth;
		/// <summary>Size at which growth stops; 0 means the party size limit.</summary>
		public int GrowthMaxSize;
		/// <summary>Hard party size limit; 0 means the game's own limit.</summary>
		public int SizeLimit;

		public static readonly ClanTuning Neutral = new ClanTuning
		{
			Group = BanditGroup.None,
			SizeMultiplier = 1f,
			CountMultiplier = 1f,
			MinParties = 0,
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
			public float? SizeMultiplier;
			public float? CountMultiplier;
			public int? MinParties;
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
			tuning.SizeLimit = settings.BanditPartySizeLimit;
			switch (tuning.Group)
			{
				case BanditGroup.Looters:
					tuning.SizeMultiplier = settings.LooterSizeMultiplier;
					tuning.CountMultiplier = settings.LooterCountMultiplier;
					tuning.MinParties = settings.LooterMinParties;
					tuning.DailyGrowth = settings.LooterDailyGrowth;
					tuning.GrowthMaxSize = settings.LooterGrowthMaxSize;
					break;
				case BanditGroup.HideoutBandits:
					tuning.SizeMultiplier = settings.HideoutBanditSizeMultiplier;
					tuning.MinParties = settings.HideoutBanditMinParties;
					tuning.DailyGrowth = settings.HideoutBanditDailyGrowth;
					tuning.GrowthMaxSize = settings.HideoutBanditGrowthMaxSize;
					break;
				case BanditGroup.Deserters:
					tuning.SizeMultiplier = settings.DeserterSizeMultiplier;
					tuning.CountMultiplier = settings.DeserterCountMultiplier;
					break;
				case BanditGroup.Naval:
					tuning.SizeMultiplier = settings.NavalSizeMultiplier;
					break;
				case BanditGroup.Creatures:
					tuning.SizeMultiplier = settings.CreatureSizeMultiplier;
					break;
			}

			if (clanOverride != null)
			{
				if (clanOverride.SizeMultiplier.HasValue)
					tuning.SizeMultiplier = clanOverride.SizeMultiplier.Value;
				if (clanOverride.CountMultiplier.HasValue)
					tuning.CountMultiplier = clanOverride.CountMultiplier.Value;
				if (clanOverride.MinParties.HasValue)
					tuning.MinParties = clanOverride.MinParties.Value;
				if (clanOverride.DailyGrowthPercent.HasValue)
					tuning.DailyGrowth = clanOverride.DailyGrowthPercent.Value / 100f;
				if (clanOverride.SizeLimit.HasValue)
					tuning.SizeLimit = clanOverride.SizeLimit.Value;
				if (clanOverride.GrowthMaxSize.HasValue)
					tuning.GrowthMaxSize = clanOverride.GrowthMaxSize.Value;
			}

			tuning.SizeMultiplier = Clamp(tuning.SizeMultiplier, 0.01f, 100f, 1f);
			tuning.CountMultiplier = Clamp(tuning.CountMultiplier, 0f, 100f, 1f);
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
			return tuning;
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
					["sizeMultiplier"] = null,
					["countMultiplier"] = null,
					["minParties"] = null,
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
				root["_help"] = "One entry per bandit faction of this profile. A null value means 'use the group setting from the mod options'. " +
					"group: Looters, HideoutBandits, Deserters, Naval or Creatures (null = detected automatically). " +
					"ignore: true makes the mod leave that faction's parties alone. " +
					"countMultiplier only applies to Looters and Deserters; minParties, dailyGrowthPercent and growthMaxSize (0 = party size limit) only to Looters and HideoutBandits. " +
					"sizeLimit is the party size limit in troops for that faction (0 = the game's own limit). " +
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
				SizeMultiplier = entry.Value<float?>("sizeMultiplier"),
				CountMultiplier = entry.Value<float?>("countMultiplier"),
				MinParties = entry.Value<int?>("minParties"),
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
