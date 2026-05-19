using UnityEngine;
using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection;

namespace FantabulousQOLmod;

public class AutoSave
{
    private void OnLevelWasLoaded(int level)
    {
        //auto save on level load
        if (level != 0)
        {
            PlayerPrefs.Save();
        }
    }

    //sausage collection
    [HarmonyPatch(typeof(CollectSausage), "KillSausage")]
    public class AutoSaveSausagePatch
    {
        public static void Postfix()
        {
            PlayerPrefs.Save();
        }
    }

    //blud sausage collection
    [HarmonyPatch(typeof(CollectBludSausage), "KillSausage")]
    public class AutoSaveBludPatch
    {
        public static void Postfix()
        {
            PlayerPrefs.Save();
        }
    }

    //Interaction with waifus
    [HarmonyPatch(typeof(WaifuAnimations), "OnMouseOver")]
    public class AutoSaveWaifuPatch
    {
        public static void Postfix()
        {
            PlayerPrefs.Save();
        }
    }

    [HarmonyPatch(typeof(MainGUI), "OnGUI")]
    public class RemoveButtonsPatch
    {
        private static bool DummyButtonSwallower(Rect rect, string text)
        {
            return false;
        }
        
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);
            
            MethodInfo originalButtonMethod = AccessTools.Method(typeof(GUI), "Button", new[] { typeof(Rect), typeof(string) });
            MethodInfo replacementMethod = AccessTools.Method(typeof(RemoveButtonsPatch), nameof(DummyButtonSwallower));

            if (originalButtonMethod == null || replacementMethod == null)
            {
                Debug.LogError("[Harmony] Critical: Could not resolve method infos.");
                return codes;
            }

            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldstr)
                {
                    string label = codes[i].operand as string;

                    if (label == "Save Game" || label == "Resume Game")
                    {
                        // Look forward for the next GUI.Button call belonging to this specific button
                        for (int j = i + 1; j < codes.Count; j++)
                        {
                            if (codes[j].opcode == OpCodes.Call && (MethodInfo)codes[j].operand == originalButtonMethod)
                            {
                                // Instead of deleting instructions and guessing stack depth, 
                                // we just redirect the call to our dummy method.
                                // The stack remains perfectly intact, preventing InvalidProgramExceptions.
                                codes[j].operand = replacementMethod;

                                break;
                            }
                        }
                    }
                }
            }
            return codes;
        }
    }

    [HarmonyPatch(typeof(MainGUI), "OnGUI")]
    public class CenterQuitButtonPatch
    {
        public static float GetCenteredXPosition()
        {
            float buttonWidth = (float)Screen.height * 0.4f;
            return ((float)Screen.width / 2f) - (buttonWidth / 2f);
        }

        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = new List<CodeInstruction>(instructions);

            MethodInfo rectMaxGetter = AccessTools.PropertyGetter(typeof(Rect), nameof(Rect.xMax));
            MethodInfo replacementXGetter = AccessTools.Method(typeof(CenterQuitButtonPatch), nameof(GetCenteredXPosition));

            if (rectMaxGetter == null || replacementXGetter == null)
            {
                Debug.LogError("[Harmony] Critical: Could not resolve Rect properties.");
                return codes;
            }

            for (int i = 0; i < codes.Count; i++)
            {
                if (codes[i].opcode == OpCodes.Ldstr && (string)codes[i].operand == "Quit Game")
                {
                    // Scan backwards from "Quit Game" to find where its Rect (rect8) is pulling the xMax value from rect7
                    for (int j = i; j > 0; j--)
                    {
                        if (codes[j].opcode == OpCodes.Call && (MethodInfo)codes[j].operand == rectMaxGetter)
                        {
                            // Instead of pulling rect7.xMax, we change it to evaluate our centering helper method.
                            codes[j].operand = replacementXGetter;

                            // CRITICAL STACK FIX: 
                            // rect7.xMax requires an instance address/value of rect7 on the stack (usually loaded via ldloca or ldloc).
                            // Since our helper method takes 0 arguments, that leftover address will corrupt the evaluation stack.
                            // We must find the instruction right before the call and change it to a Nop to clean the stack.
                            if (j > 0 && (codes[j - 1].opcode == OpCodes.Ldloca || codes[j - 1].opcode == OpCodes.Ldloc || codes[j - 1].opcode == OpCodes.Ldloca_S))
                            {
                                codes[j - 1].opcode = OpCodes.Nop;
                                codes[j - 1].operand = null;
                            }

                            return codes;
                        }
                    }
                }
            }

            return codes;
        }
    }
}
