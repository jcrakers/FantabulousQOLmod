using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Linq;

namespace FantabulousQOLmod;

public static class Patches
{
    // Patch PlayerMovement.Awake to set runBackwardSpeed from 6f
    [HarmonyPatch(typeof(PlayerMovement), "Awake")]
    public class BackwardsRunPatch
    {
        public static void Postfix(PlayerMovement __instance)
        {
            __instance.runBackwardSpeed = FantabulousQOLmod.RunBackwardSpeed.Value;
            if (__instance.runBackwardSpeed > __instance.runSidestepSpeed)
            {
                __instance.runSidestepSpeed = __instance.runBackwardSpeed;
            }
        }
    }

    // Patch ThrowBall to add to throwForce before being used
    [HarmonyPatch(typeof(ThrowBall), "Update")]
    public class ThrowBallUpdateTranspiler
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);

            for (var index = 0; index < codes.Count; index++)
            {
                var operation = codes[index];

                if (operation.opcode == OpCodes.Add)
                {
                    if (codes[index - 1].opcode == OpCodes.Conv_R4)
                    {
                        List<CodeInstruction> patch = new List<CodeInstruction>
                        {
                            new CodeInstruction(OpCodes.Ldc_R4, FantabulousQOLmod.AdditionalThrowForce.Value),
                            new CodeInstruction(OpCodes.Add)
                        };
                        codes.InsertRange(index + 1, patch);

                        break;
                    }
                }
            }

            return codes.AsEnumerable();
        }
    }
}