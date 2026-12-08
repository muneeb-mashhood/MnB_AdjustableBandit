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
	/// or an overhaul's) and only adjusts the values that model returns. With neutral settings every member
	/// returns the underlying value untouched.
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

		/// <summary>Applies a multiplier; x1.00 and non-positive base values (a disabled feature) pass through.</summary>
		internal static int Scale(int baseValue, float multiplier, int minimum)
		{
			if (baseValue <= 0 || float.IsNaN(multiplier) || Math.Abs(multiplier - 1f) < 0.0005f)
				return baseValue;
			var scaled = (int)Math.Round(baseValue * multiplier, MidpointRounding.AwayFromZero);
			return scaled < minimum ? minimum : scaled;
		}

		/// <summary>A hard value replaces the base value only when set (above 0) and the feature is not disabled.</summary>
		private static int Override(int baseValue, int hardValue)
		{
			return hardValue > 0 && baseValue > 0 ? hardValue : baseValue;
		}

		public override int NumberOfMinimumBanditPartiesInAHideoutToInfestIt =>
			Override(Inner.NumberOfMinimumBanditPartiesInAHideoutToInfestIt, Settings.PartiesToInfest);

		public override int NumberOfMaximumBanditPartiesInEachHideout =>
			Scale(Inner.NumberOfMaximumBanditPartiesInEachHideout, Settings.PartiesInHideoutMultiplier, 1);

		public override int NumberOfMaximumBanditPartiesAroundEachHideout =>
			Scale(Inner.NumberOfMaximumBanditPartiesAroundEachHideout, Settings.PartiesAroundHideoutMultiplier, 0);

		public override int NumberOfMaximumHideoutsAtEachBanditFaction =>
			Scale(Inner.NumberOfMaximumHideoutsAtEachBanditFaction, Settings.MaxHideoutsMultiplier, 0);

		public override int NumberOfInitialHideoutsAtEachBanditFaction =>
			Override(Inner.NumberOfInitialHideoutsAtEachBanditFaction, Settings.InitialHideouts);

		public override int NumberOfMinimumBanditTroopsInHideoutMission =>
			Override(Inner.NumberOfMinimumBanditTroopsInHideoutMission, Settings.MinBanditTroopsInMission);

		public override int NumberOfMaximumTroopCountForFirstFightInHideout =>
			Scale(Inner.NumberOfMaximumTroopCountForFirstFightInHideout, Settings.FirstFightCapMultiplier, 1);

		public override int NumberOfMaximumTroopCountForBossFightInHideout =>
			Scale(Inner.NumberOfMaximumTroopCountForBossFightInHideout, Settings.BossFightCapMultiplier, 1);

		public override float SpawnPercentageForFirstFightInHideoutMission
		{
			get
			{
				var percent = Settings.FirstFightSharePercent;
				return percent > 0 ? Math.Min(percent, 99) / 100f : Inner.SpawnPercentageForFirstFightInHideoutMission;
			}
		}

		public override int GetMaxSupportedNumberOfLootersForClan(Clan clan)
		{
			var baseValue = Inner.GetMaxSupportedNumberOfLootersForClan(clan);
			var tuning = BanditClans.GetTuning(clan);

			// Deserters are capped through this value alone. Looters are scaled where the game combines this
			// value with its hideout-based limit (see HarmonyPatches); only if that hook is missing do we
			// scale here instead.
			if (tuning.Group == BanditGroup.Deserters ||
				(tuning.Group == BanditGroup.Looters && !HarmonyPatches.LooterLimitPatched))
				return Scale(baseValue, tuning.CountMultiplier, 0);

			return baseValue;
		}

		public override int GetMinimumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			var settings = Settings;
			var minimum = Override(
				Inner.GetMinimumTroopCountForHideoutMission(party, isAssault),
				isAssault ? settings.PlayerAssaultMin : settings.PlayerSneakInMin);
			var maximum = GetMaximumTroopCountForHideoutMission(party, isAssault);
			return minimum > maximum ? maximum : minimum;
		}

		public override int GetMaximumTroopCountForHideoutMission(MobileParty party, bool isAssault)
		{
			var settings = Settings;
			var hardValue = isAssault ? settings.PlayerAssaultMax : settings.PlayerSneakInMax;
			if (hardValue <= 0)
				return Inner.GetMaximumTroopCountForHideoutMission(party, isAssault);

			// Same perk bonus the base game adds on top of its own number.
			if (party != null && party.HasPerk(DefaultPerks.Tactics.SmallUnitTactics))
				hardValue += (int)DefaultPerks.Tactics.SmallUnitTactics.PrimaryBonus;
			return hardValue;
		}

		public override bool IsPositionInsideNavalSafeZone(CampaignVec2 position)
		{
			return Inner.IsPositionInsideNavalSafeZone(position);
		}
	}
}
