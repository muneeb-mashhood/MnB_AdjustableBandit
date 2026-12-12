using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using System;

namespace AdjustableBandits
{
	public class MCMSettings : AttributeGlobalSettings<MCMSettings>
	{
		// A new id, so values saved by older versions (which meant different things) are not picked up.
		public override string Id => "AdjustableBandits_v4";
		public override string DisplayName => "Adjustable Bandits";
		public override string FolderName => "AdjustableBandits";
		public override string FormatType => "json";

		public void NormalizeMinMaxValues()
		{
			if (NumberOfMinimumLooterParties > NumberOfMaximumLooterParties)
				NumberOfMinimumLooterParties = NumberOfMaximumLooterParties;
			if (NumberOfMinimumDeserterParties > NumberOfMaximumDeserterParties)
				NumberOfMinimumDeserterParties = NumberOfMaximumDeserterParties;
			if (NumberOfMinimumDesertBanditParties > NumberOfMaximumDesertBanditParties)
				NumberOfMinimumDesertBanditParties = NumberOfMaximumDesertBanditParties;
			if (NumberOfMinimumSteppeBanditParties > NumberOfMaximumSteppeBanditParties)
				NumberOfMinimumSteppeBanditParties = NumberOfMaximumSteppeBanditParties;
			if (NumberOfMinimumForestBanditParties > NumberOfMaximumForestBanditParties)
				NumberOfMinimumForestBanditParties = NumberOfMaximumForestBanditParties;
			if (NumberOfMinimumMountainBanditParties > NumberOfMaximumMountainBanditParties)
				NumberOfMinimumMountainBanditParties = NumberOfMaximumMountainBanditParties;
			if (NumberOfMinimumSeaRaiderParties > NumberOfMaximumSeaRaiderParties)
				NumberOfMinimumSeaRaiderParties = NumberOfMaximumSeaRaiderParties;
			if (NumberOfMinimumNorthernPirateParties > NumberOfMaximumNorthernPirateParties)
				NumberOfMinimumNorthernPirateParties = NumberOfMaximumNorthernPirateParties;
			if (NumberOfMinimumSouthernPirateParties > NumberOfMaximumSouthernPirateParties)
				NumberOfMinimumSouthernPirateParties = NumberOfMaximumSouthernPirateParties;

		}

		#region BANDIT POPULATION
		private const string LootersGroupName = "{=adjban_group_Looters}Looters";
		private const string BanditsGroupName = "{=adjban_group_Bandits}Bandits";
		private const string SeaRaidersGroupName = "{=adjban_group_SeaRaidersCorsairs}Sea Raiders & Pirates";
		private const string DesertersGroupName = "{=adjban_group_Deserters}Deserters";
		private const string LogsGroupName = "{=adjban_group_Logs}Logs";

		[SettingPropertyFloatingInteger(
			"{=adjban_name_BanditPartySizeMultiplier}Bandit Party Size Multiplier (other bandits)",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_BanditPartySizeMultiplier}Scales other bandit party sizes (not looters, sea raiders, or pirates). Applies to newly spawned parties. [Default: 1.00]",
			Order = 12)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public float BanditMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_DesertBanditMultiplier}Desert Bandit Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_DesertBanditMultiplier}Scales desert bandit party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 0)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public float DesertBanditMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_SteppeBanditMultiplier}Steppe Bandit Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_SteppeBanditMultiplier}Scales steppe bandit party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 3)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public float SteppeBanditMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_ForestBanditMultiplier}Forest Bandit Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_ForestBanditMultiplier}Scales forest bandit party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 6)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public float ForestBanditMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_MountainBanditMultiplier}Mountain Bandit Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_MountainBanditMultiplier}Scales mountain bandit party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 9)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public float MountainBanditMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_LooterMultiplier}Looter Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterMultiplier}Scales looter party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 0)]
		[SettingPropertyGroup(
			LootersGroupName,
			GroupOrder = 1)]
		public float LooterMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_DeserterMultiplier}Deserter Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_DeserterMultiplier}Scales deserter party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 0)]
		[SettingPropertyGroup(
			DesertersGroupName,
			GroupOrder = 3)]
		public float DeserterMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_SeaRaiderMultiplier}Sea Raider Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_SeaRaiderMultiplier}Scales sea raider party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 0)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public float SeaRaiderMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_NorthernPirateMultiplier}Northern Pirate Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_NorthernPirateMultiplier}Scales northern pirate party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 3)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public float NorthernPirateMultiplier { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_SouthernPirateMultiplier}Southern Pirate Party Size Multiplier",
			0.01f,
			100.0f,
			"0.00",
			RequireRestart = false,
			HintText = "{=adjban_hint_SouthernPirateMultiplier}Scales southern pirate party sizes. Applies to newly spawned parties. [Default: 1.00]",
			Order = 6)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public float SouthernPirateMultiplier { get; set; } = 1f;

		[SettingPropertyInteger(
			"{=adjban_name_BanditPartySizeLimit}Bandit Party Size Limit (affects Movement Speed)",
			20,
			1000,
			"0",
			RequireRestart = false,
			HintText =
			"{=adjban_hint_BanditPartySizeLimit}Movement speed penalty starts when a bandit party exceeds this limit; higher values reduce or remove the penalty. [Default: 20]",
			Order = 14)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int BanditPartySizeLimit { get; set; } = 20;


		[SettingPropertyInteger(
			"{=adjban_name_MaxNumLooterParties}Maximum Number of Looter Parties",
			0,
			1000,
			"{=adjban_format_Parties}0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumLooterParties}Caps total looter parties on the world map. To have more looters than the game creates, raise the minimum. [Default: 270]",
			Order = 2)]
		[SettingPropertyGroup(
			LootersGroupName,
			GroupOrder = 1)]
		public int NumberOfMaximumLooterParties { get; set; } = GameDefaults.LooterParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumLooterParties}Minimum Number of Looter Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumLooterParties}Ensures at least this many looter parties exist on the world map. [Default: 0]",
			Order = 1)]
		[SettingPropertyGroup(
			LootersGroupName,
			GroupOrder = 1)]
		public int NumberOfMinimumLooterParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_LooterMinimumFillRate}Looter Minimum Fill Rate (per Night Hour)",
			1,
			100,
			"0'%'",
			RequireRestart = false,
			HintText = "{=adjban_hint_LooterMinimumFillRate}How fast the mod fills up to the minimum number of looter parties. Each hour of the night (22:00 to 02:00, four hours): parties spawned = (minimum - parties on the map) x this percentage. Example: minimum 200, 100 on the map, 7% -> 7, 7, 6 and 6 parties, about 25% of the gap in one night. 16% closes about half the gap per night, 44% about 90%, 100% all of it in the first hour. Only used while the minimum is above 0. [Default: 7%]",
			Order = 3)]
		[SettingPropertyGroup(
			LootersGroupName,
			GroupOrder = 1)]
		public int LooterMinimumFillRate { get; set; } = 7;

		[SettingPropertyInteger(
			"{=adjban_name_BanditMinimumFillRate}Bandit Minimum Fill Rate (per Night Hour)",
			1,
			100,
			"0'%'",
			RequireRestart = false,
			HintText = "{=adjban_hint_BanditMinimumFillRate}How fast the mod fills up to the minimum number of parties of each hideout bandit faction. Each hour of the night (22:00 to 02:00, four hours), per faction: parties spawned = (minimum - parties on the map) x this percentage. Example: minimum 40, 20 on the map, 10% -> 2 parties per hour, about 34% of the gap in one night. 16% closes about half the gap per night, 44% about 90%, 100% all of it in the first hour. Only used for factions whose minimum is above 0. [Default: 10%]",
			Order = 15)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int BanditMinimumFillRate { get; set; } = 10;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumDeserterParties}Maximum Number of Deserter Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumDeserterParties}Caps total deserter parties on the world map. [Default: 50]",
			Order = 2)]
		[SettingPropertyGroup(
			DesertersGroupName,
			GroupOrder = 3)]
		public int NumberOfMaximumDeserterParties { get; set; } = GameDefaults.DeserterParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumDeserterParties}Minimum Number of Deserter Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumDeserterParties}Deserters only appear after battles, so the game cannot be made to create them; this value is kept for the party report. [Default: 0]",
			Order = 1)]
		[SettingPropertyGroup(
			DesertersGroupName,
			GroupOrder = 3)]
		public int NumberOfMinimumDeserterParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumBanditParties}Maximum Number of Bandit Parties (other bandits)",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumBanditParties}Caps total other bandit parties (not looters, sea raiders, or pirates). [Default: 54]",
			Order = 13)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMaximumBanditParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumDesertBanditParties}Maximum Number of Desert Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumDesertBanditParties}Caps total desert bandit parties on the world map. [Default: 54]",
			Order = 2)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMaximumDesertBanditParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumDesertBanditParties}Minimum Number of Desert Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumDesertBanditParties}Ensures at least this many desert bandit parties exist on the world map. [Default: 0]",
			Order = 1)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMinimumDesertBanditParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumSteppeBanditParties}Maximum Number of Steppe Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumSteppeBanditParties}Caps total steppe bandit parties on the world map. [Default: 54]",
			Order = 5)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMaximumSteppeBanditParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumSteppeBanditParties}Minimum Number of Steppe Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumSteppeBanditParties}Ensures at least this many steppe bandit parties exist on the world map. [Default: 0]",
			Order = 4)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMinimumSteppeBanditParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumForestBanditParties}Maximum Number of Forest Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumForestBanditParties}Caps total forest bandit parties on the world map. [Default: 54]",
			Order = 8)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMaximumForestBanditParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumForestBanditParties}Minimum Number of Forest Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumForestBanditParties}Ensures at least this many forest bandit parties exist on the world map. [Default: 0]",
			Order = 7)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMinimumForestBanditParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumMountainBanditParties}Maximum Number of Mountain Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumMountainBanditParties}Caps total mountain bandit parties on the world map. [Default: 54]",
			Order = 11)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMaximumMountainBanditParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumMountainBanditParties}Minimum Number of Mountain Bandit Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumMountainBanditParties}Ensures at least this many mountain bandit parties exist on the world map. [Default: 0]",
			Order = 10)]
		[SettingPropertyGroup(
			BanditsGroupName,
			GroupOrder = 2)]
		public int NumberOfMinimumMountainBanditParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumSeaRaiderParties}Maximum Number of Sea Raider Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumSeaRaiderParties}Caps total sea raider parties on the world map. [Default: 54]",
			Order = 2)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMaximumSeaRaiderParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumSeaRaiderParties}Minimum Number of Sea Raider Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumSeaRaiderParties}Ensures at least this many sea raider parties exist on the world map. [Default: 0]",
			Order = 1)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMinimumSeaRaiderParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumNorthernPirateParties}Maximum Number of Northern Pirate Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumNorthernPirateParties}Caps total northern pirate parties on the world map. The game never has more than one per pirate spawn area. [Default: 54]",
			Order = 5)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMaximumNorthernPirateParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumNorthernPirateParties}Minimum Number of Northern Pirate Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumNorthernPirateParties}Ensures at least this many northern pirate parties exist on the world map. [Default: 0]",
			Order = 4)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMinimumNorthernPirateParties { get; set; } = 0;

		[SettingPropertyInteger(
			"{=adjban_name_MaxNumSouthernPirateParties}Maximum Number of Southern Pirate Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxNumSouthernPirateParties}Caps total southern pirate parties on the world map. The game never has more than one per pirate spawn area. [Default: 54]",
			Order = 8)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMaximumSouthernPirateParties { get; set; } = GameDefaults.BanditParties;

		[SettingPropertyInteger(
			"{=adjban_name_MinNumSouthernPirateParties}Minimum Number of Southern Pirate Parties",
			0,
			1000,
			"0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinNumSouthernPirateParties}Ensures at least this many southern pirate parties exist on the world map. [Default: 0]",
			Order = 7)]
		[SettingPropertyGroup(
			SeaRaidersGroupName,
			GroupOrder = 4)]
		public int NumberOfMinimumSouthernPirateParties { get; set; } = 0;

		#endregion

		#region HIDEOUTS
		private const string HideoutsGroupName = "{=adjban_group_Hideouts}Hideouts";

		[SettingPropertyInteger(
			"{=adjban_name_InitialHideoutsPerFaction}Initial Hideouts per Faction",
			0,
			50,
			"{=adjban_format_Hideouts}0 Hideouts",
			RequireRestart = false,
			HintText = "{=adjban_hint_InitialHideoutsPerFaction}Hideouts per bandit faction at campaign start. [Default: 7]",
			Order = 0)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfInitialHideoutsAtEachBanditFaction { get; set; } = GameDefaults.InitialHideouts;

		[SettingPropertyInteger(
			"{=adjban_name_MaxHideoutsPerFaction}Maximum Hideouts per Faction",
			0,
			100,
			"{=adjban_format_Hideouts}0 Hideouts",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxHideoutsPerFaction}Maximum hideouts per bandit faction. [Default: 9]",
			Order = 1)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfMaximumHideoutsAtEachBanditFaction { get; set; } = GameDefaults.MaximumHideouts;

		[SettingPropertyInteger(
			"{=adjban_name_MinPartiesToInfestHideout}Minimum Parties to Infest Hideout",
			1,
			10,
			"{=adjban_format_Parties}0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinPartiesToInfestHideout}Minimum bandit parties needed to infest a hideout. [Default: 2]",
			Order = 2)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfMinimumBanditPartiesInAHideoutToInfestIt { get; set; } = 2;

		[SettingPropertyInteger(
			"{=adjban_name_MaxPartiesAroundHideout}Maximum Parties around Hideout",
			1,
			100,
			"{=adjban_format_Parties}0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxPartiesAroundHideout}Maximum bandit parties roaming around a hideout. [Default: 3]",
			Order = 3)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfMaximumBanditPartiesAroundEachHideout { get; set; } = 3;

		[SettingPropertyInteger(
			"{=adjban_name_MaxPartiesInHideout}Maximum Parties in Hideout",
			1,
			10,
			"{=adjban_format_Parties}0 Parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxPartiesInHideout}Maximum bandit parties inside a hideout. [Default: 3]",
			Order = 4)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfMaximumBanditPartiesInEachHideout { get; set; } = 3;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_MaxTroopCountFirstFight}Maximum Troop Count in First Fight - Factor",
			0f,
			10f,
			"0.0",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxTroopCountFirstFight}Multiplier for the first fight troop cap in hideouts. Set to 0 for unlimited. [Default: 1.0]",
			Order = 5)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public float NumberOfMaximumTroopCountForFirstFightInHideoutFactor { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_MaxTroopCountBossFight}Maximum Troop Count in Boss Fight - Factor",
			0f,
			10f,
			"0.0",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxTroopCountBossFight}Multiplier for the boss fight troop cap in hideouts. Set to 0 for unlimited. [Default: 1.0]",
			Order = 6)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public float NumberOfMaximumTroopCountForBossFightInHideoutFactor { get; set; } = 1f;

		[SettingPropertyFloatingInteger(
			"{=adjban_name_SpawnPercFirstFight}Spawn Percentage in First Fight",
			0f,
			0.99f,
			"0%",
			RequireRestart = false,
			HintText = "{=adjban_hint_SpawnPercFirstFight}Percent of hideout troops spawned in the first fight. [Default: 80%]",
			Order = 7)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public float SpawnPercentageForFirstFightInHideoutMission { get; set; } = 0.8f;


		[SettingPropertyInteger(
			"{=adjban_name_MinBanditTroopsHideoutMission}Minimum Bandit Troops in Hideout Mission",
			1,
			100,
			"{=adjban_format_Troops}0 Troops",
			RequireRestart = false,
			HintText = "{=adjban_hint_MinBanditTroopsHideoutMission}Minimum enemy troops in a hideout mission. [Default: 10]",
			Order = 8)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int NumberOfMinimumBanditTroopsInHideoutMission { get; set; } = 10;

		[SettingPropertyInteger(
			"{=adjban_name_MaxPlayerTroopsHideoutSneakInMission}Maximum Player Troops in Hideout Sneak-In Mission",
			1,
			100,
			"{=adjban_format_Troops}0 Troops",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxPlayerTroopsHideoutSneakInMission}Maximum player troops allowed when selecting Sneak In for a hideout mission. [Default: 40]",
			Order = 9)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int PlayerMaximumTroopCountForHideoutSneakInMission { get; set; } = 40;

		[SettingPropertyInteger(
			"{=adjban_name_MaxPlayerTroopsHideoutAssaultMission}Maximum Player Troops in Hideout Assault Mission",
			1,
			100,
			"{=adjban_format_Troops}0 Troops",
			RequireRestart = false,
			HintText = "{=adjban_hint_MaxPlayerTroopsHideoutAssaultMission}Maximum player troops allowed when launching a direct hideout assault. [Default: 15]",
			Order = 10)]
		[SettingPropertyGroup(
			HideoutsGroupName,
			GroupOrder = 5)]
		public int PlayerMaximumTroopCountForHideoutAssaultMission { get; set; } = 15;
		#endregion

		#region LOGS
		[SettingPropertyBool(
			"{=adjban_name_EnableLogging}Enable Logging",
			RequireRestart = false,
			HintText = "{=adjban_hint_EnableLogging}Writes debug info to %USERPROFILE%\\Documents\\Mount and Blade II Bannerlord\\Configs\\ModLogs\\AdjustableBandits.log. [Default: Off]",
			Order = 0)]
		[SettingPropertyGroup(
			LogsGroupName,
			GroupOrder = 6)]
		public bool EnableLogging { get; set; } = false;
		#endregion

		#region ACTIONS
		private const string ActionsGroupName = "{=adjban_group_Actions}Actions";

		[SettingPropertyButton(
			"{=adjban_name_ResetSettingsFromJsonDefaults}Reset settings from defaults JSON",
			RequireRestart = false,
			HintText = "{=adjban_hint_ResetSettingsFromJsonDefaults}Loads values from ModuleData/adjustablebandits.defaults.json and applies them. Reopen MCM to view refreshed values.",
			Content = "{=adjban_content_ResetSettingsFromJsonDefaults}Reset from JSON",
			Order = 0)]
		[SettingPropertyGroup(
			ActionsGroupName,
			GroupOrder = 7)]
		public Action ResetSettingsFromJsonDefaults { get; set; } = () => SettingsReset.Apply();

		[SettingPropertyButton(
			"{=adjban_name_RemoveBanditParties}Remove all bandit parties",
			RequireRestart = false,
			HintText = "{=adjban_hint_RemoveBanditParties}Removes all bandit parties from the current game. This cannot be undone.",
			Content = "{=adjban_content_RemoveBanditParties}Remove bandits",
			Order = 1)]
		[SettingPropertyGroup(
			ActionsGroupName,
			GroupOrder = 7)]
		public Action RemoveAllBanditParties { get; set; } = () => BanditCleanup.ConfirmRemoveBanditParties();

		[SettingPropertyButton(
			"{=adjban_name_RemoveHideouts}Remove all hideouts",
			RequireRestart = false,
			HintText = "{=adjban_hint_RemoveHideouts}Removes all hideouts from the current game. This cannot be undone.",
			Content = "{=adjban_content_RemoveHideouts}Remove hideouts",
			Order = 2)]
		[SettingPropertyGroup(
			ActionsGroupName,
			GroupOrder = 7)]
		public Action RemoveAllHideouts { get; set; } = () => BanditCleanup.ConfirmRemoveHideouts();

		[SettingPropertyButton(
			"{=adjban_name_GetPartyDetails}Get Party Details",
			RequireRestart = false,
			HintText = "{=adjban_hint_GetPartyDetails}Shows total parties and average size per bandit faction; logs every party with its size.",
			Content = "{=adjban_content_GetPartyDetails}Get Party Details",
			Order = 3)]
		[SettingPropertyGroup(
			ActionsGroupName,
			GroupOrder = 7)]
		public Action ShowPartyDetails { get; set; } = () => BanditReport.Show();
		#endregion
	}

	/// <summary>
	/// The numbers the game itself uses, which are the defaults of the settings. War Sails raises three of them.
	/// </summary>
	internal static class GameDefaults
	{
		private static bool WarSails => BanditProfile.IsModuleActive("NavalDLC");

		public static int LooterParties => WarSails ? 300 : 270;
		public const int DeserterParties = 50;
		public static int InitialHideouts => WarSails ? 8 : 7;
		public static int MaximumHideouts => WarSails ? 10 : 9;
		/// <summary>Every hideout of a faction full: three parties inside and three around it.</summary>
		public static int BanditParties => MaximumHideouts * 6;
	}
}