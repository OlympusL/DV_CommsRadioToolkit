using DV;
using HarmonyLib;
using System.Reflection;
using System.Collections.Generic;
using System.Reflection.Emit;
using System;



namespace DV_CommsRadioToolkit
{

	[HarmonyPatch(typeof(CommsRadioController), nameof(CommsRadioController.UpdateModesAvailability))]
	internal static class DisableCrewVehicleSpawning_Patch
	{
		private static readonly MethodInfo stringEqualsMethod =
			AccessTools.Method(
				typeof(string),
				nameof(string.Equals),
				new[] {	typeof(string) }
			);

		private static readonly MethodInfo isCrewVehicleSpawningAllowedMethod = AccessTools.Method(
                        typeof(DisableCrewVehicleSpawning_Patch),
                        nameof(isCrewVehicleSpawningAllowed)
                );

		private static bool isCrewVehicleSpawningAllowed(bool original)
		{
			return original && !Main.settings.DisableCrewVehicleSpawn;
		}

		[HarmonyTranspiler]
		public static IEnumerable<CodeInstruction> Transpile(IEnumerable<CodeInstruction> instructions)
		{
			var matcher = new CodeMatcher(instructions);


			matcher.MatchStartForward(new CodeMatch(OpCodes.Ldstr, "Career"),
						  new CodeMatch(OpCodes.Callvirt, stringEqualsMethod)
			);

                        if (matcher.IsInvalid)
                        {
                                throw new InvalidOperationException(
                                        "[DV_CommsRadioToolkit] Failed to locate Career game mode comparison.");
                        }

                        matcher.Advance(2);

                        // Filter the original comparison result
                        matcher.Insert(
                                new CodeInstruction(OpCodes.Call, isCrewVehicleSpawningAllowedMethod)
                        );


			return matcher.InstructionEnumeration();
		}
	}

}
