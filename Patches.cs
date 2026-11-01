using HarmonyLib;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Linq;
using UnityEngine;
using System;

namespace FantabulousQOLmod;

public static class Patches
{
    // Patch player movement states
    [HarmonyPatch(typeof(PlayerMovement), "Awake")]
    public class StatesAdjustmentPatch
    {
        public static void Postfix(PlayerMovement __instance)
        {
            __instance.runBackwardSpeed = FantabulousQOLmod.RunBackwardSpeed.Value;
            if (__instance.runBackwardSpeed > __instance.runSidestepSpeed)
            {
                __instance.runSidestepSpeed = __instance.runBackwardSpeed;
            }
            __instance.jumpHeight = 6f;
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

    // Add saving to the sensitivity slider
    [HarmonyPatch(typeof(MainGUI), "OnGUI")]
    public class MainGUISensitivityPatch
    {
        private static float _cachedSensitivity = -1f;

        public static void Postfix(MainGUI __instance)
        {
            // Only run when the game is actually paused and showing the menu
            if (!__instance.paused) return;

            // Initialize our cache on the first frame it's opened
            if (_cachedSensitivity < 0f)
            {
                _cachedSensitivity = PlayerPrefs.GetFloat("Modded_MouseSensitivity", 1.0f);
            }

            // Check if the slider moved
            if (Mathf.Abs(__instance.hSliderValue - _cachedSensitivity) > 0.001f)
            {
                _cachedSensitivity = __instance.hSliderValue;
                PlayerPrefs.SetFloat("Modded_MouseSensitivity", _cachedSensitivity);
            }
        }
    }

    // Read saved sensitivity on game start
    [HarmonyPatch(typeof(MainGUI), "Start")]
    public class MainGUISensitivityReadPatch
    {
        public static void Postfix(MainGUI __instance)
        {
            float savedSensitivity = PlayerPrefs.GetFloat("Modded_MouseSensitivity", 1.0f);
            __instance.hSliderValue = savedSensitivity;
        }
    }

    // Save resolution and quality settings on deleting a save
    [HarmonyPatch(typeof(title), "OnGUI")]
    public class TitleDeleteTranspiler
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var targetMethod = AccessTools.Method(typeof(PlayerPrefs), nameof(PlayerPrefs.DeleteAll));
            var replacementMethod = AccessTools.Method(typeof(TitleDeleteTranspiler), nameof(CustomDeleteAll));

            foreach (var instruction in instructions)
            {
                // Check if this instruction calls PlayerPrefs.DeleteAll
                if (instruction.opcode == OpCodes.Call && instruction.operand as System.Reflection.MethodInfo == targetMethod)
                {
                    // Swap it out for your custom method
                    instruction.operand = replacementMethod;
                }
                yield return instruction;
            }
        }

        public static void CustomDeleteAll()
        {
            int resolutionWidth = Screen.width;
            int resolutionHeight = Screen.height;
            int qualityLevel = QualitySettings.GetQualityLevel();

            int savedResolutionWidth = PlayerPrefs.GetInt("Screenmanager Resolution Width", resolutionWidth);
            int savedResolutionHeight = PlayerPrefs.GetInt("Screenmanager Resolution Height", resolutionHeight);
            int savedFullScreen = PlayerPrefs.GetInt("Screenmanager Fullscreen", Screen.fullScreen ? 1 : 0);
            int savedQualityLevel = PlayerPrefs.GetInt("UnityGraphicsQuality", qualityLevel);

            PlayerPrefs.DeleteAll();

            PlayerPrefs.SetInt("Screenmanager Resolution Width", savedResolutionWidth);
            PlayerPrefs.SetInt("Screenmanager Resolution Height", savedResolutionHeight);
            PlayerPrefs.SetInt("Screenmanager Fullscreen", savedFullScreen);
            PlayerPrefs.SetInt("UnityGraphicsQuality", savedQualityLevel);

            Screen.SetResolution(resolutionWidth, resolutionHeight, Screen.fullScreen);
            QualitySettings.SetQualityLevel(qualityLevel);
            PlayerPrefs.Save();
        }
    }

    // Add a more obvious animation to properly convey information to the player
    [HarmonyPatch(typeof(WaifuAnimations), "OnMouseOver")]
    public class WaifuAnimationsPatch
    {
        public static void Postfix(WaifuAnimations __instance)
        {
            if (Vector3.Distance(__instance.player.transform.position, __instance.transform.position) < __instance.range && Input.GetButtonDown("Interact"))
            {
                if (PlayerPrefs.GetInt("internalSausages") < 20 && PlayerPrefs.GetInt("ShamrockKingDead") != 1)
                {
                    GameObject moveSausage = GameObject.Instantiate(GameObject.Find("sausage")) as GameObject;
                    moveSausage.transform.position = __instance.player.transform.position;
                    moveSausage.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                    moveSausage.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    moveSausage.AddComponent<TimedMove>();
                    TimedMove timedMove = moveSausage.GetComponent<TimedMove>();
                    timedMove.source = moveSausage.transform.position;
                    Vector3 targetPos = __instance.transform.position;
                    targetPos.y += 1.75f;
                    timedMove.target = targetPos;
                    timedMove.duration = 1.5f;
                }
            }
        }

        private class TimedMove : MonoBehaviour
        {
            public Vector3 source;
            public Vector3 target;
            public float duration;

            void Start()
            {
                StartCoroutine(Move());
            }

            IEnumerator Move()
            {
                float elapsed = 0f;

                while (elapsed < duration)
                {
                    float percentageComplete = elapsed / duration;

                    float smoothT = Mathf.SmoothStep(0f, 1f, percentageComplete);
                    transform.position = Vector3.Lerp(source, target, smoothT);

                    transform.Rotate(Vector3.up * 360f * Time.deltaTime);

                    float scale = Mathf.Lerp(0.5f, 0.1f, percentageComplete);
                    transform.localScale = new Vector3(scale, scale, scale);

                    elapsed += Time.deltaTime;
                    yield return null;
                }

                Destroy(gameObject);
            }
        }
    }
}