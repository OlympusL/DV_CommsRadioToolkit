using DV;
using HarmonyLib;
using System.Reflection;
using System.Collections.Generic;
using System.Reflection.Emit;
using System;



namespace DV_CommsRadioToolkit;

[HarmonyPatch(typeof(CommsRadioCarDeleter), nameof(CommsRadioCarDeleter.OnUse))]
internal static class DisableClearingBehaviour_Patch
{
        private static readonly FieldInfo pointedCarFld =
                AccessTools.Field(
                        typeof(CommsRadioCarDeleter),
                        nameof(CommsRadioCarDeleter.pointedCar));
        private static readonly MethodInfo inequalityMethod =
                AccessTools.Method(
                        typeof(UnityEngine.Object),
                        "op_Inequality",
                        new[]
                        {
                                typeof(UnityEngine.Object),
                                typeof(UnityEngine.Object)
                        }
                );
        private static readonly MethodInfo isClearingAllowedMethod =
                AccessTools.Method(
                        typeof(DisableClearingBehaviour_Patch),
                        nameof(isClearingAllowed)
                );

        private static bool isClearingAllowed(bool original)
        {
                return original && !Main.settings.DisableClearingBehaviour;
        }

        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> Transpile(IEnumerable<CodeInstruction> instructions)
        {
                var matcher = new CodeMatcher(instructions);

                matcher.MatchStartForward(
                        new CodeMatch(OpCodes.Ldfld, pointedCarFld),
                        new CodeMatch(OpCodes.Ldnull),
                        new CodeMatch(OpCodes.Call, inequalityMethod));
                if (matcher.IsInvalid)
                {
                        throw new InvalidOperationException("Failed to locate pointedCar comparison.");
                }

                matcher.Advance(3);

                matcher.Insert(
                        new CodeInstruction(OpCodes.Call, isClearingAllowedMethod));

                return matcher.InstructionEnumeration();
        }
}
