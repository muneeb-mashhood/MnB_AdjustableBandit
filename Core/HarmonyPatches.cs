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
using TaleWorlds.Localization;

namespace AdjustableBandits
{
	internal static class HarmonyPatches
	{
		private const string HarmonyId = "sy.adjustablebandits";
		private static readonly HashSet<MethodBase> PatchedSizeLimitMethods = new HashSet<MethodBase>();
		private static Harmony harmony;

		/// <summary>True when looter counts are scaled inside the game's own limit calculation.</summary>
		internal static bool LooterLimitPatched { get; private set; }

		public static void Initialize()
		{
			if (harmony != null)
				return;
			harmony = new Harmony(HarmonyId);

			// Party size at spawn needs no patch: BanditPopulationBehavior listens to the game's own
			// "party created" event. Deserters are the exception, because their troops are handed over after
			// that event, so their roster is scaled on the way in.
			TryPatch(AccessTools.Method(typeof(DesertersCampaignBehavior), "SpawnDesertersParty"), prefix: nameof(SpawnDesertersParty_Prefix));

			// Looter count: the game takes the lower of a hideout-based limit and the model's cap. Scaling the
			// combined result is the only way a multiplier has an effect whichever of the two is lower.
			LooterLimitPatched = TryPatch(
				AccessTools.Method(typeof(BanditSpawnCampaignBehavior), "GetCurrentLimitForLooters"),
				postfix: nameof(GetCurrentLimitForLooters_Postfix));
		}

		/// <summary>
		/// Patches the party size limit of whichever model is active in the running campaign. The outermost
		/// implementation is patched, so the multiplier lands on top of the base game's and any overhaul's
		/// own calculation exactly once.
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
					AdjustableBandits.LogError($"patch: '{model.GetType().FullName}' has no GetPartyMemberSizeLimit; the size limit multiplier is inactive.");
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
				if (tuning.Group == BanditGroup.Looters)
					__result = AdjustableBanditsDensityModel.Scale(__result, tuning.CountMultiplier, 0);
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"count: looter limit failed: {exc}");
			}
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

				// A hard limit replaces whatever the game or overhaul calculated; the multiplier then
				// applies to it the same way it applies to the game's own number.
				if (tuning.SizeLimit > 0)
					__result = new ExplainedNumber(tuning.SizeLimit, false, null);

				var settings = AdjustableBandits.GetSettings();
				var factor = settings.SizeLimitMultiplier;
				if (float.IsNaN(factor) || factor <= 0f)
					factor = 1f;

				if (settings.SizeLimitFollowsPartySize && tuning.SizeMultiplier > 1f)
					factor *= tuning.SizeMultiplier;

				if (Math.Abs(factor - 1f) < 0.0005f)
					return;
				__result.AddFactor(factor - 1f, new TextObject("{=adjban_text_SizeLimitFactor}Adjustable Bandits"));
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"limit: size limit multiplier failed: {exc}");
			}
		}
	}
}
