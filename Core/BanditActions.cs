using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace AdjustableBandits
{
	/// <summary>The "Get Party Details" button: what is on the map, and which values are in effect.</summary>
	internal static class BanditReport
	{
		public static void Show()
		{
			try
			{
				if (Campaign.Current == null)
				{
					InformationManager.DisplayMessage(new InformationMessage(
						new TextObject("{=adjban_text_NeedCampaign}Load a campaign first.").ToString()));
					return;
				}

				var lines = new List<string>();
				lines.Add($"Profile: {BanditProfile.DisplayName}");
				lines.Add("");

				var partiesByClan = new Dictionary<Clan, List<MobileParty>>();
				foreach (var party in MobileParty.AllBanditParties)
				{
					var clan = BanditClans.GetClan(party);
					if (clan == null)
						continue;
					if (!partiesByClan.TryGetValue(clan, out var list))
						partiesByClan[clan] = list = new List<MobileParty>();
					list.Add(party);
				}

				var totalParties = 0;
				var totalTroops = 0;
				foreach (var clan in Clan.BanditFactions.OrderBy(c => BanditClans.GetTuning(c).Group).ThenBy(c => c.StringId))
				{
					var tuning = BanditClans.GetTuning(clan);
					partiesByClan.TryGetValue(clan, out var parties);
					var count = parties?.Count ?? 0;
					var troops = parties?.Sum(p => p.MemberRoster?.TotalManCount ?? 0) ?? 0;
					var largest = count > 0 ? parties.Max(p => p.MemberRoster?.TotalManCount ?? 0) : 0;
					var average = count > 0 ? (float)troops / count : 0f;
					totalParties += count;
					totalTroops += troops;

					var group = tuning.Group == BanditGroup.None ? "ignored" : tuning.Group.ToString();
					var line = $"{clan.Name} [{clan.StringId}, {group}]: {count} parties, {troops} troops, avg {average:0.0}, largest {largest}";
					var extras = new List<string>();
					if (Math.Abs(tuning.SizeMultiplier - 1f) > 0.0005f)
						extras.Add($"size x{tuning.SizeMultiplier:0.00}");
					if (Math.Abs(tuning.CountMultiplier - 1f) > 0.0005f)
						extras.Add($"count x{tuning.CountMultiplier:0.00}");
					if (tuning.SizeLimit > 0)
						extras.Add($"size limit {tuning.SizeLimit}");
					if (tuning.MinParties > 0)
						extras.Add($"min {tuning.MinParties}");
					if (tuning.DailyGrowth > 0f)
						extras.Add($"growth {tuning.DailyGrowth:0.0%}/day up to {(tuning.GrowthMaxSize > 0 ? tuning.GrowthMaxSize.ToString() : "size limit")}");
					if (extras.Count > 0)
						line += " (" + string.Join(", ", extras) + ")";
					lines.Add(line);
				}

				lines.Add("");
				lines.Add($"TOTAL: {totalParties} parties, {totalTroops} troops");
				lines.Add("");

				var active = Campaign.Current.Models.BanditDensityModel;
				var mine = active as AdjustableBanditsDensityModel;
				if (mine == null)
				{
					lines.Add($"Hideout and count settings are inactive: '{active?.GetType().Name}' is loaded after this mod.");
				}
				else
				{
					var inner = mine.Inner;
					lines.Add($"Game values (from {inner.GetType().Name}) -> in effect:");
					AddValue(lines, "Max hideouts per faction", inner.NumberOfMaximumHideoutsAtEachBanditFaction, mine.NumberOfMaximumHideoutsAtEachBanditFaction);
					AddValue(lines, "Initial hideouts per faction", inner.NumberOfInitialHideoutsAtEachBanditFaction, mine.NumberOfInitialHideoutsAtEachBanditFaction);
					AddValue(lines, "Parties to infest", inner.NumberOfMinimumBanditPartiesInAHideoutToInfestIt, mine.NumberOfMinimumBanditPartiesInAHideoutToInfestIt);
					AddValue(lines, "Parties inside a hideout", inner.NumberOfMaximumBanditPartiesInEachHideout, mine.NumberOfMaximumBanditPartiesInEachHideout);
					AddValue(lines, "Parties around a hideout", inner.NumberOfMaximumBanditPartiesAroundEachHideout, mine.NumberOfMaximumBanditPartiesAroundEachHideout);
					AddValue(lines, "First fight troop cap", inner.NumberOfMaximumTroopCountForFirstFightInHideout, mine.NumberOfMaximumTroopCountForFirstFightInHideout);
					AddValue(lines, "Boss fight troop cap", inner.NumberOfMaximumTroopCountForBossFightInHideout, mine.NumberOfMaximumTroopCountForBossFightInHideout);
					AddValue(lines, "First fight share %", (int)Math.Round(inner.SpawnPercentageForFirstFightInHideoutMission * 100f), (int)Math.Round(mine.SpawnPercentageForFirstFightInHideoutMission * 100f));
					AddValue(lines, "Min bandits in mission", inner.NumberOfMinimumBanditTroopsInHideoutMission, mine.NumberOfMinimumBanditTroopsInHideoutMission);

					var player = MobileParty.MainParty;
					if (player != null)
					{
						AddValue(lines, "Player sneak-in min", inner.GetMinimumTroopCountForHideoutMission(player, false), mine.GetMinimumTroopCountForHideoutMission(player, false));
						AddValue(lines, "Player sneak-in max", inner.GetMaximumTroopCountForHideoutMission(player, false), mine.GetMaximumTroopCountForHideoutMission(player, false));
						AddValue(lines, "Player assault min", inner.GetMinimumTroopCountForHideoutMission(player, true), mine.GetMinimumTroopCountForHideoutMission(player, true));
						AddValue(lines, "Player assault max", inner.GetMaximumTroopCountForHideoutMission(player, true), mine.GetMaximumTroopCountForHideoutMission(player, true));
					}
				}

				lines.Add("");
				lines.Add("Per-faction overrides:");
				lines.Add(BanditClans.OverrideFilePath);

				foreach (var line in lines)
					AdjustableBandits.LogAction("party-details: " + line);

				InformationManager.ShowInquiry(
					new InquiryData(
						new TextObject("{=adjban_text_ReportTitle}Bandit Party Details").ToString(),
						string.Join("\n", lines),
						true,
						false,
						new TextObject("{=adjban_ok}OK").ToString(),
						null,
						null,
						null),
					true);
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"party-details: failed: {exc}");
			}
		}

		private static void AddValue(List<string> lines, string label, int gameValue, int effectiveValue)
		{
			lines.Add(gameValue == effectiveValue
				? $"  {label}: {gameValue}"
				: $"  {label}: {gameValue} -> {effectiveValue}");
		}
	}

	/// <summary>The two destructive buttons. Both ask for confirmation first.</summary>
	internal static class BanditCleanup
	{
		public static void ConfirmRemoveBanditParties()
		{
			Confirm(
				"{=adjban_inquiryTitle_RemoveBandits}Removing Bandits...",
				"{=adjban_inquiryText_RemoveBandits}Remove all bandit parties?\nThis cannot be undone!",
				RemoveBanditParties);
		}

		public static void ConfirmRemoveHideouts()
		{
			Confirm(
				"{=adjban_inquiryTitle_RemoveHideouts}Removing Hideouts...",
				"{=adjban_inquiryText_RemoveHideouts}Remove all hideouts?\nThis cannot be undone!",
				RemoveHideouts);
		}

		private static void Confirm(string title, string text, Action action)
		{
			if (Campaign.Current == null)
			{
				InformationManager.DisplayMessage(new InformationMessage(
					new TextObject("{=adjban_text_NeedCampaign}Load a campaign first.").ToString()));
				return;
			}

			InformationManager.ShowInquiry(
				new InquiryData(
					new TextObject(title).ToString(),
					new TextObject(text).ToString(),
					true, true,
					new TextObject("{=adjban_yes}Yes").ToString(),
					new TextObject("{=adjban_no}No").ToString(),
					() =>
					{
						try
						{
							action();
						}
						catch (Exception exc)
						{
							AdjustableBandits.LogError($"cleanup: failed: {exc}");
						}
					},
					() => { }));
		}

		private static void RemoveBanditParties()
		{
			var partiesRemoved = 0;
			var partiesInSettlement = 0;
			var partiesInMapEvent = 0;
			var troopsRemoved = 0;
			var troopsInSettlement = 0;
			var troopsInMapEvent = 0;

			foreach (var party in MobileParty.AllBanditParties.ToList())
			{
				if (party == null)
					continue;
				var size = party.MemberRoster?.TotalManCount ?? 0;
				if (party.CurrentSettlement != null)
				{
					partiesInSettlement++;
					troopsInSettlement += size;
					continue;
				}
				if (party.Party?.MapEvent != null)
				{
					partiesInMapEvent++;
					troopsInMapEvent += size;
					continue;
				}
				troopsRemoved += size;
				DestroyPartyAction.Apply(null, party);
				partiesRemoved++;
			}

			InformationManager.DisplayMessage(new InformationMessage(
				"Bandit Party Removal:" +
				$"\n {partiesRemoved} parties removed ({troopsRemoved} troops)" +
				$"\n {partiesInSettlement} parties in hideouts were not removed ({troopsInSettlement} troops)" +
				$"\n {partiesInMapEvent} parties could not be removed due to map events ({troopsInMapEvent} troops)"));
			AdjustableBandits.LogAction(
				$"remove-bandit-parties: removed={partiesRemoved} troopsRemoved={troopsRemoved} " +
				$"hideoutParties={partiesInSettlement} hideoutTroops={troopsInSettlement} " +
				$"mapEventParties={partiesInMapEvent} mapEventTroops={troopsInMapEvent}");
		}

		private static void RemoveHideouts()
		{
			var hideoutsCleared = 0;
			var hideoutsStillOccupied = 0;
			var partiesRemoved = 0;
			var partiesInMapEvent = 0;
			var troopsRemoved = 0;
			var troopsInMapEvent = 0;

			foreach (var hideout in Hideout.All.ToList())
			{
				if (hideout == null)
					continue;
				var parties = hideout.GetDefenderParties(MapEvent.BattleTypes.Hideout)?.ToList();
				if (parties == null || parties.Count == 0)
					continue;

				// The list also holds the hideout's own settlement party, so only count real bandit parties.
				if (!parties.Any(p => p?.MobileParty != null))
					continue;

				var blocked = false;
				foreach (var party in parties)
				{
					if (party?.MobileParty == null)
						continue;
					var size = party.MemberRoster?.TotalManCount ?? 0;
					if (party.MapEvent != null)
					{
						troopsInMapEvent += size;
						partiesInMapEvent++;
						blocked = true;
						continue;
					}
					troopsRemoved += size;
					DestroyPartyAction.Apply(null, party.MobileParty);
					partiesRemoved++;
				}

				if (blocked)
					hideoutsStillOccupied++;
				else
					hideoutsCleared++;
			}

			InformationManager.DisplayMessage(new InformationMessage(
				"Hideout Removal:" +
				$"\n {hideoutsCleared} hideouts cleared" +
				$"\n {hideoutsStillOccupied} hideouts not cleared (battle in progress)" +
				$"\n {partiesRemoved} parties removed from hideouts ({troopsRemoved} troops)" +
				$"\n {partiesInMapEvent} parties could not be removed due to map events ({troopsInMapEvent} troops)"));
			AdjustableBandits.LogAction(
				$"remove-hideouts: cleared={hideoutsCleared} stillOccupied={hideoutsStillOccupied} " +
				$"partiesRemoved={partiesRemoved} troopsRemoved={troopsRemoved} " +
				$"mapEventParties={partiesInMapEvent} mapEventTroops={troopsInMapEvent}");
		}
	}
}
