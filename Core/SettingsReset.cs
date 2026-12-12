using MCM.Abstractions;
using MCM.Abstractions.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using TaleWorlds.Library;

namespace AdjustableBandits
{
	/// <summary>
	/// The "Reset from JSON" button. The defaults file lists every value setting by name; a value missing
	/// from it falls back to the built-in default, and the file is created when it does not exist.
	/// </summary>
	internal static class SettingsReset
	{
		internal const string DefaultsFileName = "adjustablebandits.defaults.json";

		private static IEnumerable<PropertyInfo> ValueProperties =>
			typeof(MCMSettings)
				.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
				.Where(p => p.CanRead && p.CanWrite && (p.PropertyType == typeof(int) || p.PropertyType == typeof(float) || p.PropertyType == typeof(bool)));

		public static void Apply()
		{
			try
			{
				var settings = AdjustableBandits.GetSettings();
				var builtIn = new MCMSettings();
				var path = ResolvePath();
				JObject file = null;
				var source = "built-in defaults";

				if (File.Exists(path))
				{
					try
					{
						file = JObject.Parse(File.ReadAllText(path));
						source = path;
					}
					catch (Exception exc)
					{
						AdjustableBandits.LogError($"reset: '{path}' could not be read, built-in defaults are used: {exc.Message}");
					}
				}
				else
				{
					TryWriteDefaults(path, builtIn);
				}

				var count = 0;
				foreach (var property in ValueProperties)
				{
					var value = property.GetValue(builtIn);
					var token = file?.GetValue(property.Name, StringComparison.OrdinalIgnoreCase);
					if (token != null && token.Type != JTokenType.Null)
					{
						try
						{
							value = Convert.ChangeType(((JValue)token).Value, property.PropertyType, CultureInfo.InvariantCulture);
						}
						catch (Exception exc)
						{
							AdjustableBandits.LogError($"reset: value of '{property.Name}' in '{path}' is invalid, built-in default is used: {exc.Message}");
						}
					}
					property.SetValue(settings, value);
					count++;
				}

				settings.NormalizeMinMaxValues();
				try
				{
					BaseSettingsProvider.Instance?.SaveSettings(settings);
				}
				catch (Exception exc)
				{
					AdjustableBandits.LogError($"reset: the settings could not be saved: {exc.Message}");
				}

				AdjustableBandits.LogAction($"reset-from-json: {count} settings set from {source}.");
				InformationManager.DisplayMessage(new InformationMessage(
					"Adjustable Bandits: settings reset from defaults JSON. Reopen MCM to view refreshed values."));
			}
			catch (Exception exc)
			{
				AdjustableBandits.LogError($"reset-from-json: failed: {exc}");
				InformationManager.DisplayMessage(new InformationMessage("Adjustable Bandits: reset failed, see log.", new Color(1f, 0f, 0f)));
			}
		}

		private static string ResolvePath()
		{
			var assemblyDir = Path.GetDirectoryName(typeof(AdjustableBandits).Assembly.Location) ?? "";
			return Path.GetFullPath(Path.Combine(assemblyDir, "..", "..", "ModuleData", DefaultsFileName));
		}

		private static void TryWriteDefaults(string path, MCMSettings builtIn)
		{
			try
			{
				var root = new JObject();
				foreach (var property in ValueProperties)
					root[property.Name] = JToken.FromObject(property.GetValue(builtIn));
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				File.WriteAllText(path, root.ToString(Formatting.Indented));
			}
			catch
			{
				// The module folder may be read-only; the built-in defaults are applied either way.
			}
		}
	}
}
