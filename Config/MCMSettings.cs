using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using System;

namespace AdjustableBandits
{
	/// <summary>
	/// Every setting is neutral by default: multipliers are x1.00 and hard values are 0 ("use game value").
	/// With untouched settings the mod changes nothing, whatever the game or an overhaul mod provides.
	/// Settings are stored per profile (see <see cref="BanditProfile"/>), so values tuned for the base game
	/// never leak into an overhaul playthrough.
	/// </summary>
	public class MCMSettings : AttributeGlobalSettings<MCMSettings>
	{
		public override string Id => "AdjustableBandits_v2_" + BanditProfile.Id;
		public override string DisplayName => "Adjustable Bandits (" + BanditProfile.DisplayName + ")";
		public override string FolderName => "AdjustableBandits";
		public override string FormatType => "json";

		private const string GeneralGroupName = "{=adjban_group_General}General";
		private const string LootersGroupName = "{=adjban_group_Looters}Looters";
		private const string HideoutBanditsGroupName = "{=adjban_group_HideoutBandits}Hideout Bandits";
		private const string DesertersGroupName = "{=adjban_group_Deserters}Deserters";
		private const string NavalGroupName = "{=adjban_group_Naval}Pirates (naval bandits)";
		private const string CreaturesGroupName = "{=adjban_group_Creatures}Creatures and Special Bands";
		private const string HideoutsGroupName = "{=adjban_group_Hideouts}Hideouts";
		private const string LogsGroupName = "{=adjban_group_Logs}Logs";
		private const string ActionsGroupName = "{=adjban_group_Actions}Actions";

		#region GENERAL
		[SettingPropertyInteger(
			"{=adjban_name_BanditPartySizeLimit}Bandit Party Size Limit",
			0, 5000, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_BanditPartySizeLimit}Number of troops a bandit party can hold before it counts as oversized and moves slower (20 in the base game). Also the size at which daily growth stops unless a growth maximum size is set. The multiplier below is applied on top of this value. [Default: 0 = use game value]",
			Order = 0)]
		[SettingPropertyGroup(GeneralGroupName, GroupOrder = 0)]
		public int BanditPartySizeLimit { get; set; } = 0;
		[SettingPropertyFloatingInteger(
			"{=adjban_name_SizeLimitMultiplier}Bandit Party Size Limit Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_SizeLimitMultiplier}Multiplies the party size limit of bandit parties (the game's 20, or the limit set above). Parties above their limit move slower; unless a growth maximum size is set, daily growth stops at this limit. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(GeneralGroupName, GroupOrder = 0)]
		public float SizeLimitMultiplier { get; set; } = 1f;

		[SettingPropertyBool(
			"{=adjban_name_SizeLimitFollowsPartySize}Size Limit Follows Party Size Multiplier",
			RequireRestart = false,
			HintText = "{=adjban_hint_SizeLimitFollowsPartySize}Also multiplies the size limit of each bandit party by its group's party size multiplier (when above 1.00), so enlarged parties are not slowed down. [Default: Off]",
			Order = 1)]
		[SettingPropertyGroup(GeneralGroupName, GroupOrder = 0)]
		public bool SizeLimitFollowsPartySize { get; set; } = false;
		#endregion

		#region LOOTERS
		[SettingPropertyFloatingInteger(
			"{=adjban_name_LooterSizeMultiplier}Looter Party Size Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterSizeMultiplier}Multiplies the size the game rolls for newly spawned looter parties. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(LootersGroupName, GroupOrder = 1)]
		public float LooterSizeMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_LooterCountMultiplier}Looter Party Count Multiplier",
			0f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterCountMultiplier}Multiplies the number of looter parties the game keeps on the map. [Default: 1.00 = unchanged]",
			Order = 1)]
		[SettingPropertyGroup(LootersGroupName, GroupOrder = 1)]
		public float LooterCountMultiplier { get; set; } = 1f;

		[SettingPropertyInteger(
			"{=adjban_name_LooterMinParties}Minimum Looter Parties",
			0, 5000, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterMinParties}Keeps at least this many looter parties on the map. Missing parties are spawned by the game's own looter spawner (at night, spread around towns and villages). [Default: 0 = off]",
			Order = 2)]
		[SettingPropertyGroup(LootersGroupName, GroupOrder = 1)]
		public int LooterMinParties { get; set; } = 0;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_LooterDailyGrowth}Looter Daily Growth",
			0f, 1f, "0.0%",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterDailyGrowth}Average daily growth of every living looter party. The daily amount is random and growth stops at the growth maximum size (by default the party size limit). A defeated party is replaced by a new, small one. [Default: 0% = off]",
			Order = 3)]
		[SettingPropertyGroup(LootersGroupName, GroupOrder = 1)]
		public float LooterDailyGrowth { get; set; } = 0f;

		[SettingPropertyInteger(
			"{=adjban_name_LooterGrowthMaxSize}Looter Growth Maximum Size",
			0, 5000, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterGrowthMaxSize}Party size at which daily growth of looter parties stops. Parties above their party size limit move slower, so raise the size limit multiplier as well if they should keep their speed. [Default: 0 = the party size limit]",
			Order = 4)]
		[SettingPropertyGroup(LootersGroupName, GroupOrder = 1)]
		public int LooterGrowthMaxSize { get; set; } = 0;
		#endregion

		#region HIDEOUT BANDITS
		[SettingPropertyFloatingInteger(
			"{=adjban_name_HideoutBanditSizeMultiplier}Hideout Bandit Party Size Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_HideoutBanditSizeMultiplier}Multiplies the size the game rolls for newly spawned parties of every bandit faction that owns hideouts. Boss parties are not changed. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(HideoutBanditsGroupName, GroupOrder = 2)]
		public float HideoutBanditSizeMultiplier { get; set; } = 1f;

		[SettingPropertyInteger(
			"{=adjban_name_HideoutBanditMinParties}Minimum Parties per Bandit Faction",
			0, 5000, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_HideoutBanditMinParties}Keeps at least this many parties for each bandit faction that owns hideouts. Missing parties are spawned by the game's own bandit spawner around that faction's hideouts. [Default: 0 = off]",
			Order = 1)]
		[SettingPropertyGroup(HideoutBanditsGroupName, GroupOrder = 2)]
		public int HideoutBanditMinParties { get; set; } = 0;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_HideoutBanditDailyGrowth}Hideout Bandit Daily Growth",
			0f, 1f, "0.0%",
			RequireRestart = false,
			HintText = "{=adjban_hint_HideoutBanditDailyGrowth}Average daily growth of every living hideout bandit party, including parties resting inside hideouts. The daily amount is random and growth stops at the growth maximum size (by default the party size limit). [Default: 0% = off]",
			Order = 2)]
		[SettingPropertyGroup(HideoutBanditsGroupName, GroupOrder = 2)]
		public float HideoutBanditDailyGrowth { get; set; } = 0f;

		[SettingPropertyInteger(
			"{=adjban_name_HideoutBanditGrowthMaxSize}Hideout Bandit Growth Maximum Size",
			0, 5000, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_HideoutBanditGrowthMaxSize}Party size at which daily growth of hideout bandit parties stops. Parties above their party size limit move slower, so raise the size limit multiplier as well if they should keep their speed. [Default: 0 = the party size limit]",
			Order = 3)]
		[SettingPropertyGroup(HideoutBanditsGroupName, GroupOrder = 2)]
		public int HideoutBanditGrowthMaxSize { get; set; } = 0;
		#endregion

		#region DESERTERS
		[SettingPropertyFloatingInteger(
			"{=adjban_name_DeserterSizeMultiplier}Deserter Party Size Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_DeserterSizeMultiplier}Multiplies the size of deserter parties formed after battles. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(DesertersGroupName, GroupOrder = 3)]
		public float DeserterSizeMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_DeserterCountMultiplier}Deserter Party Count Multiplier",
			0f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_DeserterCountMultiplier}Multiplies the maximum number of deserter parties (50 in the base game). Deserters still only appear after battles. [Default: 1.00 = unchanged]",
			Order = 1)]
		[SettingPropertyGroup(DesertersGroupName, GroupOrder = 3)]
		public float DeserterCountMultiplier { get; set; } = 1f;
		#endregion

		#region NAVAL
		[SettingPropertyFloatingInteger(
			"{=adjban_name_NavalSizeMultiplier}Pirate Party Size Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_NavalSizeMultiplier}Multiplies the crew size of newly spawned naval bandit parties (War Sails pirates). Their number and spawn points stay under the game's control. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(NavalGroupName, GroupOrder = 4)]
		public float NavalSizeMultiplier { get; set; } = 1f;
		#endregion

		#region CREATURES
		[SettingPropertyFloatingInteger(
			"{=adjban_name_CreatureSizeMultiplier}Creature Band Size Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_CreatureSizeMultiplier}Multiplies the size of newly spawned bands that an overhaul mod spawns with its own rules (for example spiders and trolls). Their number stays under the overhaul's control. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(CreaturesGroupName, GroupOrder = 5)]
		public float CreatureSizeMultiplier { get; set; } = 1f;
		#endregion

		#region HIDEOUTS
		[SettingPropertyFloatingInteger(
			"{=adjban_name_MaxHideoutsMultiplier}Maximum Hideouts per Faction Multiplier",
			0f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxHideoutsMultiplier}Multiplies how many infested hideouts each bandit faction may have (9 in the base game). More hideouts also means more bandit parties. [Default: 1.00 = unchanged]",
			Order = 0)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public float MaxHideoutsMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_PartiesAroundHideoutMultiplier}Parties around Hideout Multiplier",
			0f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_PartiesAroundHideoutMultiplier}Multiplies how many bandit parties roam per infested hideout (3 in the base game). [Default: 1.00 = unchanged]",
			Order = 1)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public float PartiesAroundHideoutMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_PartiesInHideoutMultiplier}Parties inside Hideout Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_PartiesInHideoutMultiplier}Multiplies how many bandit parties may rest inside one hideout (3 in the base game). [Default: 1.00 = unchanged]",
			Order = 2)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public float PartiesInHideoutMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_FirstFightCapMultiplier}Hideout First Fight Troop Cap Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_FirstFightCapMultiplier}Multiplies the maximum number of bandits in the first hideout fight (22 to 33 in the base game, rising with your progress). [Default: 1.00 = unchanged]",
			Order = 3)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public float FirstFightCapMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_BossFightCapMultiplier}Hideout Boss Fight Troop Cap Multiplier",
			0.1f, 100f, "0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_BossFightCapMultiplier}Multiplies the maximum number of bandits in the hideout boss fight (6 to 11 in the base game, rising with your progress). [Default: 1.00 = unchanged]",
			Order = 4)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public float BossFightCapMultiplier { get; set; } = 1f;

		[SettingPropertyInteger(
			"{=adjban_name_InitialHideouts}Initial Hideouts per Faction",
			0, 50, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_InitialHideouts}Infested hideouts per bandit faction when a new campaign starts (7 in the base game). Only affects new campaigns. [Default: 0 = use game value]",
			Order = 5)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int InitialHideouts { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_PartiesToInfest}Parties Needed to Infest a Hideout",
			0, 10, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_PartiesToInfest}Bandit parties that must be inside a hideout for it to count as infested (2 in the base game). [Default: 0 = use game value]",
			Order = 6)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int PartiesToInfest { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_FirstFightSharePercent}First Fight Share of Bandits (%)",
			0, 99, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_FirstFightSharePercent}Percentage of the hideout's bandits that fight in the first phase (80 in the base game). [Default: 0 = use game value]",
			Order = 7)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int FirstFightSharePercent { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MinBanditTroopsInMission}Minimum Bandits in Hideout Mission",
			0, 200, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinBanditTroopsInMission}Minimum number of bandits in a hideout mission (10 in the base game). [Default: 0 = use game value]",
			Order = 8)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int MinBanditTroopsInMission { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_PlayerSneakInMin}Player Troops for Sneak-In: Minimum",
			0, 200, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_PlayerSneakInMin}Lower bound of the player troop count for a hideout sneak-in (25 in the base game). [Default: 0 = use game value]",
			Order = 9)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int PlayerSneakInMin { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_PlayerSneakInMax}Player Troops for Sneak-In: Maximum",
			0, 200, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_PlayerSneakInMax}Upper bound of the player troop count for a hideout sneak-in (40 in the base game, before perk bonuses). [Default: 0 = use game value]",
			Order = 10)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int PlayerSneakInMax { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_PlayerAssaultMin}Player Troops for Assault: Minimum",
			0, 200, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_PlayerAssaultMin}Lower bound of the player troop count for a direct hideout assault (8 in the base game). [Default: 0 = use game value]",
			Order = 11)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int PlayerAssaultMin { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_PlayerAssaultMax}Player Troops for Assault: Maximum",
			0, 200, "0",
			RequireRestart = false,
			HintText = "{=adjban_hint_PlayerAssaultMax}Upper bound of the player troop count for a direct hideout assault (15 in the base game, before perk bonuses). [Default: 0 = use game value]",
			Order = 12)]
		[SettingPropertyGroup(HideoutsGroupName, GroupOrder = 6)]
		public int PlayerAssaultMax { get; set; } = 0;
		#endregion

		#region LOGS
		[SettingPropertyBool(
			"{=adjban_name_EnableLogging}Enable Logging",
			RequireRestart = false,
			HintText = "{=adjban_hint_EnableLogging}Writes debug info to %USERPROFILE%\\Documents\\Mount and Blade II Bannerlord\\Configs\\ModLogs\\AdjustableBandits.log. [Default: Off]",
			Order = 0)]
		[SettingPropertyGroup(LogsGroupName, GroupOrder = 7)]
		public bool EnableLogging { get; set; } = false;
		#endregion

		#region ACTIONS
		[SettingPropertyButton(
			"{=adjban_name_GetPartyDetails}Get Party Details",
			RequireRestart = false,
			HintText = "{=adjban_hint_ShowBanditReport}Shows every bandit faction of the current campaign with its group, party count and average size, plus the game's values next to the values in effect. Also tells where the per-faction override file is.",
			Content = "{=adjban_content_GetPartyDetails}Get Party Details",
			Order = 0)]
		[SettingPropertyGroup(ActionsGroupName, GroupOrder = 8)]
		public Action ShowPartyDetails { get; set; } = () => BanditReport.Show();

		[SettingPropertyButton(
			"{=adjban_name_RemoveBanditParties}Remove all bandit parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_RemoveBanditParties}Removes all bandit parties from the current game. This cannot be undone.",
			Content = "{=adjban_content_RemoveBanditParties}Remove bandits",
			Order = 1)]
		[SettingPropertyGroup(ActionsGroupName, GroupOrder = 8)]
		public Action RemoveAllBanditParties { get; set; } = () => BanditCleanup.ConfirmRemoveBanditParties();

		[SettingPropertyButton(
			"{=adjban_name_RemoveHideouts}Remove all hideouts",
			RequireRestart = false,
			HintText = "{=adjban_hint_RemoveHideouts}Removes all hideouts from the current game. This cannot be undone.",
			Content = "{=adjban_content_RemoveHideouts}Remove hideouts",
			Order = 2)]
		[SettingPropertyGroup(ActionsGroupName, GroupOrder = 8)]
		public Action RemoveAllHideouts { get; set; } = () => BanditCleanup.ConfirmRemoveHideouts();

		[SettingPropertyButton(
			"{=adjban_name_ResetToDefaults}Reset all settings to defaults",
			RequireRestart = false,
			HintText = "{=adjban_hint_ResetToDefaults}Sets every setting of this profile back to its default (multipliers 1.00, hard values 0 = game value, growth and minimums off) and saves. Reopen the mod options to see the refreshed values. The per-faction override file is not changed.",
			Content = "{=adjban_content_ResetToDefaults}Reset to defaults",
			Order = 3)]
		[SettingPropertyGroup(ActionsGroupName, GroupOrder = 8)]
		public Action ResetToDefaults { get; set; } = () => SettingsReset.Confirm();
		#endregion
	}
}
