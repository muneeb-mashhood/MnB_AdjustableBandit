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
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"session: start-up failed: {exc}");
			}
		}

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

					var count = MBRandom.RoundRandomized(shortfall * FillRate(AdjustableBandits.GetSettings().BanditMinimumFillRate));
					for (var i = 0; i < count; i++)
						SpawnBanditPartyMethod.Invoke(spawner, new object[] { clan });
					if (count > 0)
						AdjustableBandits.WriteLog($"minimums: {count} parties spawned for '{clan.StringId}' (had {clan.WarPartyComponents.Count - count}, minimum {tuning.MinParties})");
				}
				else if (FactionHelper.IsLooterFaction(clan))
				{
					if (SpawnLooterPartyMethod == null || AdjustableBanditsDensityModel.GetBaseLooterCap(clan) <= 0)
						return;

					var count = MBRandom.RoundRandomized(shortfall * FillRate(AdjustableBandits.GetSettings().LooterMinimumFillRate));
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

		/// <summary>Share of the shortfall spawned in one night hour, from a percentage setting.</summary>
		private static float FillRate(int percent)
		{
			return Math.Max(1, Math.Min(100, percent)) / 100f;
		}

		private void ReportOnce(string key, string message)
		{
			if (reportedProblems.Add(key))
				AdjustableBandits.LogError(message);
		}
	}
}
