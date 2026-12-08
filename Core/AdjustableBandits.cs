using MCM.Abstractions.Base.Global;
using System;
using System.IO;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace AdjustableBandits
{
	public class AdjustableBandits : MBSubModuleBase
	{
		private static readonly MCMSettings FallbackSettings = new MCMSettings();
		private static MCMSettings settings;
		private static readonly string LogPath = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
			"Mount and Blade II Bannerlord",
			"Configs",
			"ModLogs",
			"AdjustableBandits.log");

		/// <summary>
		/// TEMP-LOG: test phase switch. While true, routine detail and the extra test output are written
		/// whatever the logging setting says. Set to false (and remove the TEMP-LOG blocks) after testing.
		/// </summary>
		internal static readonly bool TemporaryVerbose = false;

		private bool isInitialized;

		/// <summary>The MCM settings, or neutral values (which change nothing) while MCM is not available.</summary>
		public static MCMSettings GetSettings()
		{
			if (settings != null)
				return settings;

			try
			{
				settings = GlobalSettings<MCMSettings>.Instance;
			}
			catch (Exception exc)
			{
				LogError($"settings: failed to read MCM settings: {exc}");
			}

			return settings ?? FallbackSettings;
		}

		protected override void OnBeforeInitialModuleScreenSetAsRoot()
		{
			base.OnBeforeInitialModuleScreenSetAsRoot();
			EnsureInitialized();
		}

		protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
			try
			{
				base.OnGameStart(game, gameStarterObject);
				EnsureInitialized();

				if (!(game.GameType is Campaign))
					return;
				if (!(gameStarterObject is CampaignGameStarter campaignGameStarter))
					throw new Exception($"Unknown {nameof(gameStarterObject)}: '{gameStarterObject?.GetType()}'");

				// The generic overload hands our model the one registered before it, so it can build on it.
				campaignGameStarter.AddModel<BanditDensityModel>(new AdjustableBanditsDensityModel());
				campaignGameStarter.AddBehavior(new BanditPopulationBehavior());
			}
			catch (Exception exc)
			{
				ReportFailure(nameof(OnGameStart), exc);
			}
		}

		private void EnsureInitialized()
		{
			if (isInitialized)
				return;

			try
			{
				HarmonyPatches.Initialize();
				isInitialized = true;
			}
			catch (Exception exc)
			{
				ReportFailure("Harmony patches", exc);
			}
		}

		private static void ReportFailure(string stage, Exception exc)
		{
			var text = $"ERROR: Adjustable Bandits failed to initialize ({stage}): ";
			try
			{
				InformationManager.DisplayMessage(new InformationMessage(text + exc.GetType(), new Color(1f, 0f, 0f)));
			}
			catch
			{
				// The message log may not exist yet this early.
			}
			LogError(text + Environment.NewLine + exc);
		}

		/// <summary>Problems are always written to the log file.</summary>
		internal static void LogError(string message)
		{
			Append(message);
		}

		/// <summary>One-off facts worth having when a user reports a problem; always written.</summary>
		internal static void LogInfo(string message)
		{
			Append(message);
		}

		/// <summary>Results of an action the user triggered from the options screen; always written.</summary>
		internal static void LogAction(string message)
		{
			Append("action: " + message);
		}

		/// <summary>Routine detail, written only when logging is switched on.</summary>
		internal static void WriteLog(string message)
		{
			try
			{
				if (!TemporaryVerbose && !GetSettings().EnableLogging)
					return;
			}
			catch
			{
				return;
			}
			Append(message);
		}

		private static void Append(string message)
		{
			try
			{
				var dir = Path.GetDirectoryName(LogPath);
				if (!string.IsNullOrWhiteSpace(dir))
					Directory.CreateDirectory(dir);
				File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
			}
			catch
			{
				// Logging must never break the game.
			}
		}
	}
}
