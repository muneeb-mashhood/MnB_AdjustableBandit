using MCM.Abstractions;
using MCM.Abstractions.Base;
using System;
using System.Reflection;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace AdjustableBandits
{
	/// <summary>The "Reset to defaults" button: every value setting goes back to what a fresh install has.</summary>
	internal static class SettingsReset
	{
		public static void Confirm()
		{
			InformationManager.ShowInquiry(
				new InquiryData(
					new TextObject("{=adjban_inquiryTitle_ResetToDefaults}Reset Settings").ToString(),
					new TextObject("{=adjban_inquiryText_ResetToDefaults}Set all Adjustable Bandits settings of this profile back to their defaults?").ToString(),
					true, true,
					new TextObject("{=adjban_yes}Yes").ToString(),
					new TextObject("{=adjban_no}No").ToString(),
					Apply,
					() => { }));
		}

		private static void Apply()
		{
			try
			{
				var settings = AdjustableBandits.GetSettings();
				var count = CopyDefaults(settings);

				// Tell MCM the values changed and write them to the profile's settings file.
				var provider = BaseSettingsProvider.Instance;
				if (provider != null)
					provider.SaveSettings(settings);

				AdjustableBandits.LogAction($"reset-to-defaults: {count} settings reset for profile '{BanditProfile.Id}'.");
				InformationManager.DisplayMessage(new InformationMessage(
					new TextObject("{=adjban_text_ResetDone}Adjustable Bandits: settings reset to defaults. Reopen the mod options to see them.").ToString()));
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"reset-to-defaults: failed: {exc}");
				InformationManager.DisplayMessage(new InformationMessage("Adjustable Bandits: reset failed, see log.", new Color(1f, 0f, 0f)));
			}
		}

		/// <summary>
		/// Copies every number and switch from a freshly constructed settings object, so the defaults are
		/// always the ones declared in <see cref="MCMSettings"/> and never a second list that could drift.
		/// </summary>
		internal static int CopyDefaults(MCMSettings target)
		{
			var defaults = new MCMSettings();
			var count = 0;
			foreach (var property in typeof(MCMSettings).GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
			{
				if (!property.CanRead || !property.CanWrite)
					continue;
				var type = property.PropertyType;
				if (type != typeof(int) && type != typeof(float) && type != typeof(bool))
					continue;

				var value = property.GetValue(defaults);
				if (Equals(property.GetValue(target), value))
					continue;
				property.SetValue(target, value);
				target.OnPropertyChanged(property.Name);
				count++;
			}
			return count;
		}
	}
}
