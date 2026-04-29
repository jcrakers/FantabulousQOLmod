using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Linq;
using UnityEngine;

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

    // Patch pause menu to add sphere friend orange display
    [HarmonyPatch(typeof(MainGUI), "OnGUI")]
    public class MainGUIStartPatch
    {
        public static void Postfix(MainGUI __instance)
        {
            if (!__instance.paused) return;
            
            Component throwBall = __instance.shooter.GetComponent("ThrowBall");
            if (throwBall == null) return;
            
            float iconWidth = Screen.width / 25;
            float spacing = 1.5f * iconWidth;

            float xPos = Screen.width / 30 + (2.0f * spacing); 
            float yPos = Screen.height - Screen.width / 20 - Screen.height / 8;

            bool unlockedWep3Field = PlayerPrefs.GetInt("Shot3Unlocked") == 1;
            Rect iconRect = new Rect(xPos, yPos, iconWidth, iconWidth);

            if (unlockedWep3Field)
            {
                GUI.Box(iconRect, GUIContent.none);

                Color oldColor = GUI.color;
                GUI.color = new Color(1f, 0.5f, 0f, 1f); 

                float padding = iconWidth * 0.075f; 
                Rect sphereIconRect = new Rect(
                    xPos + padding, 
                    yPos + padding, 
                    iconWidth - (padding * 2), 
                    iconWidth - (padding * 2)
                );

                GUI.DrawTexture(sphereIconRect, __instance.sphere1Icon);

                GUI.color = oldColor;
            } 
            else 
            {
                GUI.Box(iconRect, __instance.blankText);
            }

        }
    }
}