using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace AdjustableBandits
{
	/// <summary>Changes to bandit rosters: the size multiplier at spawn and the daily growth of living parties.</summary>
	internal static class PartyScaling
	{
		/// <summary>
		/// Multiplies the non-hero troops of a roster. Rounding is randomised so small stacks scale correctly
		/// on average, and at least one troop always remains.
		/// </summary>
		public static int ScaleRoster(TroopRoster roster, float multiplier)
		{
			if (roster == null || float.IsNaN(multiplier) || Math.Abs(multiplier - 1f) < 0.0005f)
				return 0;

			var regulars = roster.TotalRegulars;
			if (regulars <= 0)
				return 0;

			if (multiplier < 1f)
			{
				var target = MBRandom.RoundRandomized(regulars * multiplier);
				if (target < 1)
					target = 1;
				var removeCount = regulars - target;
				if (removeCount <= 0)
					return 0;
				roster.RemoveNumberOfNonHeroTroopsRandomly(removeCount);
				return -removeCount;
			}

			var added = 0;
			foreach (var element in roster.GetTroopRoster().ToList())
			{
				var character = element.Character;
				if (character == null || character.IsHero || element.Number <= 0)
					continue;
				var addCount = MBRandom.RoundRandomized(element.Number * (multiplier - 1f));
				if (addCount <= 0)
					continue;
				roster.AddToCounts(character, addCount);
				added += addCount;
			}
			return added;
		}

		/// <summary>Size multiplier for a party that the game has just created from a template.</summary>
		public static void ApplySpawnMultiplier(MobileParty party, Clan clan)
		{
			if (party == null || party.MemberRoster == null)
				return;

			var tuning = BanditClans.GetTuning(clan ?? BanditClans.GetClan(party));
			if (tuning.Group == BanditGroup.None)
				return;

			var before = party.MemberRoster.TotalManCount;
			var delta = ScaleRoster(party.MemberRoster, tuning.SizeMultiplier);
			if (delta != 0)
				AdjustableBandits.WriteLog($"size: {before} -> {before + delta} party='{party.StringId}' group={tuning.Group} multiplier={tuning.SizeMultiplier:0.###}");
		}

		/// <summary>
		/// One day of growth for every living bandit party whose group has growth switched on.
		/// A party grows by a random amount around the configured rate and never beyond the growth maximum size (by default its party size limit).
		/// </summary>
		public static void DailyGrowth()
		{
			var parties = MobileParty.AllBanditParties;
			if (parties == null || parties.Count == 0)
				return;

			var tunings = new Dictionary<Clan, ClanTuning>();
			var grownParties = 0;
			var addedTroops = 0;

			// Growing a roster does not add or remove parties, but iterate a copy anyway.
			foreach (var party in parties.ToList())
			{
				if (party == null || !party.IsActive || party.MemberRoster == null)
					continue;
				if (party.MapEvent != null || party.IsCurrentlyUsedByAQuest)
					continue;
				if (party.BanditPartyComponent != null && party.BanditPartyComponent.IsBossParty)
					continue;

				var clan = BanditClans.GetClan(party);
				if (clan == null)
					continue;
				if (!tunings.TryGetValue(clan, out var tuning))
				{
					tuning = BanditClans.GetTuning(clan);
					tunings[clan] = tuning;
				}
				if (tuning.DailyGrowth <= 0f)
					continue;

				var size = party.MemberRoster.TotalManCount;
				if (size <= 0)
					continue;
				var ceiling = tuning.GrowthMaxSize > 0 ? tuning.GrowthMaxSize : party.Party.PartySizeLimit;
				var room = ceiling - size;
				if (room <= 0)
					continue;

				// Between zero and twice the rate, so the average equals the rate and parties drift apart.
				var addCount = MBRandom.RoundRandomized(size * tuning.DailyGrowth * MBRandom.RandomFloatRanged(0f, 2f));
				if (addCount > room)
					addCount = room;
				if (addCount <= 0)
					continue;

				var added = AddTroops(party, clan, addCount);
				if (added > 0)
				{
					grownParties++;
					addedTroops += added;
				}
			}

			if (grownParties > 0)
				AdjustableBandits.WriteLog($"growth: {addedTroops} troops added to {grownParties} parties");
		}

		/// <summary>
		/// Adds troops in the proportions of the faction's own party template, so a grown party has the same
		/// mix of weak and strong troops a large spawned party would have.
		/// </summary>
		private static int AddTroops(MobileParty party, Clan clan, int count)
		{
			var candidates = new List<(CharacterObject, float)>();
			var template = clan.DefaultPartyTemplate;
			if (template?.Stacks != null)
			{
				foreach (var stack in template.Stacks)
				{
					if (stack.Character != null && !stack.Character.IsHero && stack.MaxValue > 0)
						candidates.Add((stack.Character, stack.MaxValue));
				}
			}

			if (candidates.Count == 0)
			{
				foreach (var element in party.MemberRoster.GetTroopRoster())
				{
					if (element.Character != null && !element.Character.IsHero && element.Number > 0)
						candidates.Add((element.Character, element.Number));
				}
			}

			if (candidates.Count == 0)
				return 0;

			var additions = new Dictionary<CharacterObject, int>();
			for (var i = 0; i < count; i++)
			{
				var character = MBRandom.ChooseWeighted(candidates);
				if (character == null)
					continue;
				additions[character] = additions.TryGetValue(character, out var existing) ? existing + 1 : 1;
			}

			var added = 0;
			foreach (var addition in additions)
			{
				party.MemberRoster.AddToCounts(addition.Key, addition.Value);
				added += addition.Value;
			}
			return added;
		}
	}
}
