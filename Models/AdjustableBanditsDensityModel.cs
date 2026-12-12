using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;

namespace AdjustableBandits
{
	/// <summary>
	/// Sits on top of whatever bandit density model was registered before it (the base game's, War Sails',
	/// or an overhaul's) and replaces the values that model returns with the ones from the settings.
	/// </summary>
	internal sealed class AdjustableBanditsDensityModel : BanditDensityModel
	{
		private static AdjustableBanditsDensityModel current;
		private BanditDensityModel fallback;

		public AdjustableBanditsDensityModel()
		{
			current = this;
		}

		/// <summary>The model below this one in the chain.</summary>
		internal BanditDensityModel Inner => BaseModel ?? (fallback ?? (fallback = new DefaultBanditDensityModel()));

		internal static AdjustableBanditsDensityModel Current => current;

		/// <summary>Looter slots the game or overhaul gives a faction, before this mod's multiplier.</summary>
		internal static int GetBaseLooterCap(Clan clan)
		{
			try
			{
				var model = current;
				if (model == null || clan == null)
					return 0;
				return model.Inner.GetMaxSupportedNumberOfLootersForClan(clan);
			}
			catch
			{
				return 0;
			}
		}

		private static MCMSettings Settings => AdjustableBandits.GetSettings();

		/// <summary>
		/// The setting replaces the game's value. A game value of zero or less means the game has the
		/// feature switched off for now (story restrictions) and is passed through.
		/// </summary>
		private static int Hard(int baseValue, int setting)
		{
			return baseValue <= 0 ? baseValue : (setting < 0 ? 0 : setting);
		}

		/// <summary>The fight caps move with the player's progress, so they stay factors. Zero lifts the cap.</summary>
		private static int Factor(int baseValue, float factor)
		{
			if (baseValue <= 0 || float.IsNaN(factor) || Math.Abs(factor - 1f) < 0.0005f)
				return baseValue;
			if (factor <= 0f)
				return 1000000;
			var scaled = (int)Math.Round(baseValue * factor, MidpointRounding.AwayFromZero);
			return scaled < 1 ? 1 : scaled;
		}

		public override int NumberOfMinimumBanditPartiesInAHideoutToInfestIt =>
			Hard(Inner.NumberOfMinimumBanditPartiesInAHideoutToInfestIt, Math.Max(1, Settings.NumberOfMinimumBanditPartiesInAHideoutToInfestIt));

		public override int NumberOfMaximumBanditPartiesInEachHideout =>
			Hard(Inner.NumberOfMaximumBanditPartiesInEachHideout, Math.Max(1, Settings.NumberOfMaximumBanditPartiesInEachHideout));

		public override int NumberOfMaximumBanditPartiesAroundEachHideout =>
			Hard(Inner.NumberOfMaximumBanditPartiesAroundEachHideout, Math.Max(1, Settings.NumberOfMaximumBanditPartiesAroundEachHideout));

		public override int NumberOfMaximumHideoutsAtEachBanditFaction =>
			Hard(Inner.NumberOfMaximumHideoutsAtEachBanditFaction, Settings.NumberOfMaximumHideoutsAtEachBanditFaction);

		public override int NumberOfInitialHideoutsAtEachBanditFaction =>
			Hard(Inner.NumberOfInitialHideoutsAtEachBanditFaction, Settings.NumberOfInitialHideoutsAtEachBanditFaction);

		public override int NumberOfMinimumBanditTroopsInHideoutMission =>
			Hard(Inner.NumberOfMinimumBanditTroopsInHideoutMission, Math.Max(1, Settings.NumberOfMinimumBanditTroopsInHideoutMission));

		public override int NumberOfMaximumTroopCountForFirstFightInHideout =>
			Factor(Inner.NumberOfMaximumTroopCountForFirstFightInHideout, Settings.NumberOfMaximumTroopCountForFirstFightInHideoutFactor);

		public override int NumberOfMaximumTroopCountForBossFightInHideout =>
			Factor(Inner.NumberOfMaximumTroopCountForBossFightInHideout, Settings.NumberOfMaximumTroopCountForBossFightInHideoutFactor);

		public override float SpawnPercentageForFirstFightInHideoutMission
		{
			get
			{
				var share = Settings.SpawnPercentageForFirstFightInHideoutMission;
				if (float.IsNaN(share))
					return Inner.SpawnPercentageForFirstFightInHideoutMission;
				return share < 0f ? 0f : (share > 0.99f ? 0.99f : share);
			}
		}

		public override int GetMaxSupportedNumberOfLootersForClan(Clan clan)
		{
			var baseValue = Inner.GetMaxSupportedNumberOfLootersForClan(clan);
			var tuning = BanditClans.GetTuning(clan);

			// Zero or less: the game or overhaul gives this faction no parties (for now).
			if (baseValue <= 0 || tuning.MaxParties < 0)
				return baseValue;

			switch (tuning.Group)
			{
				case BanditGroup.Deserters:
					return tuning.MaxParties;
				case BanditGroup.Naval:
					// The game's number is its count of pirate spawn areas, which cannot be exceeded.
					return Math.Min(baseValue, tuning.MaxParties);
				default:
					// Looters are capped where the game combines this number with its hideout-based limit,
					// hideout bandits where their parties are spawned (see HarmonyPatches).
					return baseValue;
			}
		}

		public override int GetMinimumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			var minimum = Inner.GetMinimumTroopCountForHideoutMission(party, isAssault);
			var maximum = GetMaximumTroopCountForHideoutMission(party, isAssault);
			return minimum > maximum ? maximum : minimum;
		}

		public override int GetMaximumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			var settings = Settings;
			var maximum = isAssault
				? settings.PlayerMaximumTroopCountForHideoutAssaultMission
				: settings.PlayerMaximumTroopCountForHideoutSneakInMission;
			if (maximum < 1)
				maximum = 1;

			// Same perk bonus the base game adds on top of its own number.
			if (party != null && party.HasPerk(DefaultPerks.Tactics.SmallUnitTactics))
				maximum += (int)DefaultPerks.Tactics.SmallUnitTactics.PrimaryBonus;
			return maximum;
		}

		public override bool IsPositionInsideNavalSafeZone(CampaignVec2 position)
		{
			return Inner.IsPositionInsideNavalSafeZone(position);
		}
	}
}
