using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;

namespace AdjustableBandits
{
	internal static class HarmonyPatches
	{
		private const string HarmonyId = "sy.adjustablebandits";
		private static readonly HashSet<MethodBase> PatchedSizeLimitMethods = new HashSet<MethodBase>();
		private static Harmony harmony;



		public static void Initialize()
		{
			if (harmony != null)
				return;
			harmony = new Harmony(HarmonyId);

			// Party size at spawn needs no patch: BanditPopulationBehavior listens to the game's own
			// "party created" event. Deserters are the exception, because their troops are handed over after
			// that event, so their roster is scaled on the way in.
			TryPatch(AccessTools.Method(typeof(DesertersCampaignBehavior), "SpawnDesertersParty"), prefix: nameof(SpawnDesertersParty_Prefix));

			// Looter count: the game takes the lower of a hideout-based limit and the model's number; the
			// maximum from the settings caps that result.
			TryPatch(
				AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "GetCurrentLimitForLooters"),
				postfix: nameof(GetCurrentLimitForLooters_Postfix));

			// Hideout bandits have no count the game asks a model for, so their maximum stops the spawn itself.
			TryPatch(
				AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "SpawnBanditParty"),
				prefix: nameof(SpawnBanditParty_Prefix));
		}

		/// <summary>
		/// Patches the party size limit of whichever model is active in the running campaign. The outermost
		/// implementation is patched, so the limit from the settings is the final word.
		/// </summary>
		public static void PatchActiveSizeLimitModel()
		{
			try
			{
				if (harmony == null)
					Initialize();

				var model = Campaign.Current?.Models?.PartySizeLimitModel;
				if (model == null)
					return;

				var method = model.GetType()
					.GetMethods(BindingFlags.Public | BindingFlags.Instance)
					.FirstOrDefault(m => m.Name == "GetPartyMemberSizeLimit" && m.ReturnType == typeof(ExplainedNumber));
				if (method == null)
				{
					AdjustableBandits.LogError($"patch: '{model.GetType().FullName}' has no GetPartyMemberSizeLimit; the size limit setting is inactive.");
					return;
				}

				// Harmony needs the method as declared on the type that implements it.
				var parameterTypes = method.GetParameters().Select(p => p.ParameterType).ToArray();
				var target = method.DeclaringType == null
					? method
					: (AccessTools.DeclaredMethod(method.DeclaringType, method.Name, parameterTypes) ?? method);

				if (PatchedSizeLimitMethods.Contains(target))
					return;
				if (TryPatch(target, postfix: nameof(GetPartyMemberSizeLimit_Postfix)))
				{
					PatchedSizeLimitMethods.Add(target);
					AdjustableBandits.LogInfo($"patch: size limit hooked on '{target.DeclaringType?.FullName}'.");
				}
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"patch: size limit hook failed: {exc}");
			}
		}

		private static bool TryPatch(MethodBase target, string prefix = null, string postfix = null)
		{
			var name = prefix ?? postfix;
			if (target == null)
			{
				AdjustableBandits.LogError($"patch: game method for '{name}' was not found; that feature is inactive.");
				return false;
			}

			try
			{
				harmony.Patch(
					target,
					prefix: prefix == null ? null : new HarmonyMethod(typeof(HarmonyPatches), prefix),
					postfix: postfix == null ? null : new HarmonyMethod(typeof(HarmonyPatches), postfix));
				return true;
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"patch: '{name}' failed: {exc}");
				return false;
			}
		}

		private static void SpawnDesertersParty_Prefix(TroopRoster troops)
		{
			try
			{
				if (troops == null)
					return;
				var deserters = Clan.BanditFactions.FirstOrDefault(c => c.StringId == "deserters");
				var tuning = BanditClans.GetTuning(deserters);
				if (tuning.Group == BanditGroup.None)
					return;
				PartyScaling.ScaleRoster(troops, tuning.SizeMultiplier);
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"size: deserter multiplier failed: {exc}");
			}
		}

		private static void GetCurrentLimitForLooters_Postfix(Clan clan, ref int __result)
		{
			try
			{
				var tuning = BanditClans.GetTuning(clan);
				if (tuning.Group == BanditGroup.Looters && tuning.MaxParties >= 0 && __result > tuning.MaxParties)
					__result = tuning.MaxParties;
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"count: looter limit failed: {exc}");
			}
		}

		private static bool SpawnBanditParty_Prefix(Clan __0)
		{
			try
			{
				var tuning = BanditClans.GetTuning(__0);
				if (tuning.Group == BanditGroup.HideoutBandits && tuning.MaxParties >= 0 && __0.WarPartyComponents.Count >= tuning.MaxParties)
					return false;
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"count: bandit maximum failed: {exc}");
			}
			return true;
		}

		private static void GetPartyMemberSizeLimit_Postfix(PartyBase __0, ref ExplainedNumber __result)
		{
			try
			{
				// Positional, because an overhaul's model may name the parameter differently.
				var mobileParty = __0?.MobileParty;
				if (mobileParty == null || !mobileParty.IsBandit)
					return;

				var tuning = BanditClans.GetTuning(BanditClans.GetClan(mobileParty));
				if (tuning.Group == BanditGroup.None)
					return;

				// The limit from the settings (or the per-faction file) replaces whatever the game calculated.
				if (tuning.SizeLimit > 0)
					__result = new ExplainedNumber(tuning.SizeLimit, false, null);
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"limit: size limit failed: {exc}");
			}
		}
	}
}
