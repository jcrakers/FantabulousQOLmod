using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Linq;
using UnityEngine;

namespace FantabulousQOLmod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    public static GameObject robotHealerTemplate;

    static readonly float runBackwardSpeed = 10f; // 6f -> 10f default
    static readonly float additionalThrowForce = 10f; // add 10f to throwForce default

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        
        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll();
    }

    private void OnLevelWasLoaded(int level)
    {
        Logger.LogInfo("Map Name: " + Application.loadedLevelName);
        // Initialize robot healer for level 2
        if (level == 2)
        {
            if (robotHealerTemplate == null)
            {
                Application.LoadLevel("circlefriendfightyplace");
            }
            else
            {
                // Find all objects that might be the player
                GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

                if (players.Length > 1)
                {
                    Logger.LogInfo($"Redundant players found: {players.Length}. Cleaning up...");
                    // Keep players[0], destroy the rest
                    for (int i = players.Length - 1; i >= 0; i--)
                    {
                        Destroy(players[i]);
                    }
                }

                Invoke("InitializeRobotHealer", 0.2f);
            }
        }

        // Capture RobotHealer template for use in level 2
        if (level == 3 && robotHealerTemplate == null)
        {
            var foundRobot = GameObject.Find("RobotHealer");
            if (foundRobot != null)
            {
                CopyRobotHealer(foundRobot);
                Application.LoadLevel("hub");
            }
            else
            {
                Logger.LogError("RobotHealer not found in Level3!");
            }
        }
    }

    private void CopyRobotHealer(GameObject foundRobot)
    {
        robotHealerTemplate = Instantiate(foundRobot) as GameObject;
        DontDestroyOnLoad(robotHealerTemplate);
        robotHealerTemplate.SetActive(false);
        Logger.LogInfo($"RobotHealer template loaded: {robotHealerTemplate != null}");
    }

    private void InitializeRobotHealer()
    {
        Vector3 position = new Vector3(-139f, 33.3f, 32.4f);
        Quaternion spawnRotation = Quaternion.Euler(270, 180, 0);
        GameObject robotHealer = Instantiate(robotHealerTemplate, position, spawnRotation) as GameObject;
        robotHealer.SetActive(true);
        robotHealer.name = "HubHealer";

        DialogueLogic _dialogueLogic = robotHealer.GetComponent<DialogueLogic>();

        _dialogueLogic.dialogue = RandomizeDialogue();

        Logger.LogInfo($"HubHealer initialized");
    }

    private static string RandomizeDialogue()
    {
        string[] dialogues = [
            "Sample text!",
            "Always bet on Papyrus Knight!",
            "Oh god, oh fuck! I forgot my dialogue.",
            "Sorry ladies, I'm sigma!",
            "Facebook minon memes were peak comedy!",
            "I'm not a robot, I'm a robot!",
            "When is Fantaria coming out, huh Fantabuloso?",
            "The animatronics do get a bit quirky at night!",
            "I have all the Spherefriend bodypillows. No you can't have any!",
            "The Shamrock King is dummy thick, ngl.",
            "I love Untertail. Sorry, I meant Undertale."
        ];
        return dialogues[new System.Random().Next(dialogues.Length)];
    }

    // Patch PlayerMovement.Awake to set runBackwardSpeed from 6f
    [HarmonyPatch(typeof(PlayerMovement), "Awake")]
    public class BackwardsRunPatch
    {
        public static void Postfix(PlayerMovement __instance)
        {
            __instance.runBackwardSpeed = runBackwardSpeed;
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
                            new CodeInstruction(OpCodes.Ldc_R4, additionalThrowForce),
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
