using HarmonyLib;
using System;
using UnityModManagerNet;

namespace DV_CommsRadioToolkit
{
    [EnableReloading]
    public static class Main
    {
        public static UnityModManager.ModEntry? mod;
        public static Settings settings = new Settings();

        static public bool Load(UnityModManager.ModEntry modEntry)
        {
            mod = modEntry;

            try
            {
                settings = Settings.Load<Settings>(modEntry);
            }
            catch (Exception e)
			{
				mod?.Logger.Error($"[DV_CommsRadioToolkit] Failed to load settings: {e}");
			}

            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnToggle = OnToggle;

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
			settings.DisableCrewVehicleSpawn = UnityEngine.GUILayout.Toggle(
				settings.DisableCrewVehicleSpawn,
				"Disable crew vehicle spawning menu"
			);
			settings.DisableClearingBehaviour = UnityEngine.GUILayout.Toggle(
				settings.DisableClearingBehaviour,
				"Disable radio clearing"
			);
			settings.DisableDirectJunctionSwitchingBehaviour = UnityEngine.GUILayout.Toggle(
				settings.DisableDirectJunctionSwitchingBehaviour,
				"Disable direct radio junction switching behaviour"
			);
            settings.Draw();
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save();
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Harmony harmony = new Harmony(modEntry.Info.Id);

            if (value)
            {
				try {
					harmony.PatchAll();
				}
				catch (Exception e)
				{
					modEntry.Logger.LogException("[DV_CommsRadioToolkit] Failed to apply patches:", e);
					harmony.UnpatchAll(modEntry.Info.Id);
				}
            }
            else
            {
				harmony.UnpatchAll(modEntry.Info.Id);
				return false;
            }
            return true;
        }

        public static void DebugLog(Func<string> message)
        {
            if (settings.enableLogging)
                mod?.Logger.Log(message());
        }
    }
}
