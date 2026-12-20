using HarmonyLib;

namespace DV_CommsRadioToolkit
{
        [HarmonyPatch(typeof(JunctionSwitcherManager), "UpdateJunctionControl")]
        internal static class DisableDirectSwitchingBehaviour_Patch
        {
                static bool Prefix(
                    JunctionSwitcher switcher,
                    JunctionSwitchRemoteControllable junctionControl,
                    bool indirectlyPointing
                )
                {
                        if (Main.settings.DisableDirectJunctionSwitchingBehaviour
                                && switcher is JunctionSwitcher
                                && !indirectlyPointing) return false;
                        return true;
                }
        }
}
