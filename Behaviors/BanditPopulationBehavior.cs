using HarmonyLib;
using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace AdjustableBandits
{
	/// <summary>
	/// Keeps the configured minimum number of parties per faction and runs the daily growth.
	/// Minimum parties are never created by this mod directly: the shortfall is handed to the game's own
	/// bandit spawner, so placement, equipment, gold, food and orders are whatever the base game or the
	/// active overhaul does for a normal spawn.
	/// </summary>
	internal sealed class BanditPopulationBehavior : CampaignBehaviorBase
	{
		// The game fills a shortfall at these hourly rates during the night; minimum parties use the same pace.
		private const float BanditSpawnRatio = 0.1f;
		private const float LooterSpawnRatio = 0.07f;

		private static readonly MethodInfo SpawnBanditPartyMethod = AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "SpawnBanditParty");
		private static readonly MethodInfo SpawnLooterPartyMethod = AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "SpawnLooterParty");
		private readonly HashSet<string> reportedProblems = new HashSet<string>();

		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
			CampaignEvents.MobilePartyCreated.AddNonSerializedListener(this, OnMobilePartyCreated);
			CampaignEvents.HourlyTickClanEvent.AddNonSerializedListener(this, HourlyTickClan);
			CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, DailyTick);
		}

		public override void SyncData(IDataStore dataStore)
		{
		}

		private void OnSessionLaunched(CampaignGameStarter starter)
		{
			try
			{
				BanditClans.LoadOverrides();
				HarmonyPatches.PatchActiveSizeLimitModel();

				var activeModel = Campaign.Current?.Models?.BanditDensityModel;
				if (!(activeModel is AdjustableBanditsDensityModel))
				{
					var message = $"Adjustable Bandits: another mod's bandit model ('{activeModel?.GetType().FullName}') is loaded after this mod, so hideout and count settings have no effect. Move Adjustable Bandits below it in the load order.";
					AdjustableBandits.LogError(message);
					InformationManager.DisplayMessage(new InformationMessage(message, new Color(1f, 0.6f, 0f)));
				}
				else
				{
					var inner = ((AdjustableBanditsDensityModel)activeModel).Inner;
					AdjustableBandits.LogInfo($"session: profile '{BanditProfile.Id}', sitting on '{inner.GetType().FullName}', {Clan.BanditFactions.Count()} bandit factions.");
				}

				TempLogSettings();
				TempLogFactions("session");
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"session: start-up failed: {exc}");
			}
		}

		#region TEMP-LOG (test phase only; remove with AdjustableBandits.TemporaryVerbose)
		private static void TempLogSettings()
		{
			if (!AdjustableBandits.TemporaryVerbose)
				return;
			try
			{
				var settings = AdjustableBandits.GetSettings();
				var values = settings.GetType()
					.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
					.Where(p => p.CanRead && p.GetIndexParameters().Length == 0 && (p.PropertyType.IsPrimitive || p.PropertyType == typeof(string)))
					.Select(p => $"{p.Name}={Convert.ToString(p.GetValue(settings), System.Globalization.CultureInfo.InvariantCulture)}");
				AdjustableBandits.WriteLog("settings: " + string.Join(", ", values));

				var model = Campaign.Current?.Models?.BanditDensityModel;
				if (model != null)
					AdjustableBandits.WriteLog(
						$"model: max hideouts per faction={model.NumberOfMaximumHideoutsAtEachBanditFaction}, initial hideouts={model.NumberOfInitialHideoutsAtEachBanditFaction}, " +
						$"parties around hideout={model.NumberOfMaximumBanditPartiesAroundEachHideout}, parties in hideout={model.NumberOfMaximumBanditPartiesInEachHideout}, " +
						$"parties to infest={model.NumberOfMinimumBanditPartiesInAHideoutToInfestIt}, min troops in hideout mission={model.NumberOfMinimumBanditTroopsInHideoutMission}, " +
						$"first fight cap={model.NumberOfMaximumTroopCountForFirstFightInHideout}, boss fight cap={model.NumberOfMaximumTroopCountForBossFightInHideout}, " +
						$"first fight share={model.SpawnPercentageForFirstFightInHideoutMission:0.##}");
			}
			catch (Exception exc)
			{
				AdjustableBandits.WriteLog($"settings: dump failed: {exc.Message}");
			}
		}

		/// <summary>One line per bandit faction: the values in effect and what is on the map right now.</summary>
		private static void TempLogFactions(string tag)
		{
			if (!AdjustableBandits.TemporaryVerbose)
				return;
			try
			{
				foreach (var clan in Clan.BanditFactions)
				{
					if (clan == null)
						continue;
					var tuning = BanditClans.GetTuning(clan);
					var sizes = clan.WarPartyComponents
						.Where(c => c?.MobileParty?.MemberRoster != null)
						.Select(c => c.MobileParty.MemberRoster.TotalManCount)
						.ToList();
					var limits = clan.WarPartyComponents
						.Where(c => c?.MobileParty?.Party != null)
						.Select(c => c.MobileParty.Party.PartySizeLimit)
						.ToList();
					var hideouts = Hideout.All.Count(h => h?.Settlement != null && h.Settlement.Culture == clan.Culture && h.IsInfested);
					AdjustableBandits.WriteLog(
						$"{tag}: faction '{clan.StringId}' group={tuning.Group} | settings: size x{tuning.SizeMultiplier:0.##}, count x{tuning.CountMultiplier:0.##}, " +
						$"min parties {tuning.MinParties}, growth {tuning.DailyGrowth:0.#%}/day, growth max {tuning.GrowthMaxSize}, size limit {tuning.SizeLimit} | " +
						$"map: parties {sizes.Count}, troops {sizes.Sum()}, size min/avg/max {(sizes.Count > 0 ? sizes.Min() : 0)}/{(sizes.Count > 0 ? sizes.Average() : 0):0.#}/{(sizes.Count > 0 ? sizes.Max() : 0)}, " +
						$"party size limit min/max {(limits.Count > 0 ? limits.Min() : 0)}/{(limits.Count > 0 ? limits.Max() : 0)}, infested hideouts {hideouts}, " +
						$"looter cap {Campaign.Current.Models.BanditDensityModel.GetMaxSupportedNumberOfLootersForClan(clan)}" +
						(tuning.MinParties <= 0
							? ""
							: sizes.Count >= tuning.MinParties
								? $" -> minimum {tuning.MinParties} REACHED ({sizes.Count - tuning.MinParties} above)"
								: $" -> minimum {tuning.MinParties} not reached yet, {tuning.MinParties - sizes.Count} short (filled at night, {(tuning.Group == BanditGroup.Looters ? "7" : "10")}% of the shortfall per hour)"));
				}
			}
			catch (Exception exc)
			{
				AdjustableBandits.WriteLog($"{tag}: faction summary failed: {exc.Message}");
			}
		}
		#endregion

		/// <summary>
		/// The game raises this once a new party has its roster from its template, whoever spawned it (the
		/// base game, War Sails or an overhaul). Parties whose troops are handed over later arrive empty and
		/// are left alone.
		/// </summary>
		private void OnMobilePartyCreated(MobileParty party)
		{
			try
			{
				if (party == null || !party.IsBandit)
					return;
				if (party.BanditPartyComponent != null && party.BanditPartyComponent.IsBossParty)
					return;
				PartyScaling.ApplySpawnMultiplier(party, null);
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"size: spawn multiplier failed: {exc}");
			}
		}

		private void DailyTick()
		{
			try
			{
				PartyScaling.DailyGrowth();
				TempLogFactions($"day {(int)CampaignTime.Now.ToDays}");
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"growth: daily growth failed: {exc}");
			}
		}

		private void HourlyTickClan(Clan clan)
		{
			try
			{
				if (clan == null || !clan.IsBanditFaction || !Campaign.Current.IsNight)
					return;

				var tuning = BanditClans.GetTuning(clan);
				if (tuning.MinParties <= 0)
					return;

				var shortfall = tuning.MinParties - clan.WarPartyComponents.Count;
				if (shortfall <= 0)
					return;

				var spawner = Campaign.Current.GetCampaignBehavior<BanditSpawnCampaignBehavior>();
				if (spawner == null)
				{
					ReportOnce("spawner", "minimums: the game's bandit spawner is not present in this campaign; minimum parties are inactive.");
					return;
				}

				var model = Campaign.Current.Models.BanditDensityModel;
				var isHideoutClan = clan.Culture != null && clan.Culture.CanHaveSettlement && !clan.HasNavalNavigationCapability;

				if (isHideoutClan)
				{
					// A zero here means the game has bandits switched off for now (story restrictions).
					if (SpawnBanditPartyMethod == null || model.NumberOfMaximumHideoutsAtEachBanditFaction <= 0)
						return;
					if (!Hideout.All.Any(h => h?.Settlement != null && h.Settlement.Culture == clan.Culture))
					{
						ReportOnce("nohideout:" + clan.StringId, $"minimums: faction '{clan.StringId}' has no hideout of its own culture on this map; no minimum parties are spawned for it.");
						return;
					}

					var count = MBRandom.RoundRandomized(shortfall * BanditSpawnRatio);
					for (var i = 0; i < count; i++)
						SpawnBanditPartyMethod.Invoke(spawner, new object[] { clan });
					if (count > 0)
						AdjustableBandits.WriteLog($"minimums: {count} parties spawned for '{clan.StringId}' (had {clan.WarPartyComponents.Count - count}, minimum {tuning.MinParties})");
				}
				else if (FactionHelper.IsLooterFaction(clan))
				{
					if (SpawnLooterPartyMethod == null || AdjustableBanditsDensityModel.GetBaseLooterCap(clan) <= 0)
						return;

					var count = MBRandom.RoundRandomized(shortfall * LooterSpawnRatio);
					for (var i = 0; i < count; i++)
						SpawnLooterPartyMethod.Invoke(spawner, new object[] { clan, false });
					if (count > 0)
						AdjustableBandits.WriteLog($"minimums: {count} parties spawned for '{clan.StringId}' (had {clan.WarPartyComponents.Count - count}, minimum {tuning.MinParties})");
				}
			}
			catch (Exception exc)
			{
				ReportOnce("failed:" + clan?.StringId, $"minimums: spawning for '{clan?.StringId}' failed: {exc}");
			}
		}

		private void ReportOnce(string key, string message)
		{
			if (reportedProblems.Add(key))
				AdjustableBandits.LogError(message);
		}
	}
}
