using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FantabulousQOLmod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class FantabulousQOLmod : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;

    public static ConfigEntry<float> RunBackwardSpeed;
    public static ConfigEntry<float> AdditionalThrowForce;
    public static ConfigEntry<bool> EnableHealRobot;

    private void Awake()
    {
        // Initialize config
        RunBackwardSpeed = Config.Bind("General", "Run Backward Speed", 10f, 
            new ConfigDescription("Speed for running backward (default: 10f, base game: 6f, base forward: 14f)", new AcceptableValueRange<float>(2f, 14f)));
        
        AdditionalThrowForce = Config.Bind("General", "Additional Throw Force", 10f, 
            new ConfigDescription("Additional force to add to throw actions (default: 10f)", new AcceptableValueRange<float>(0f, 150f)));
        
        EnableHealRobot = Config.Bind("General", "Enable Heal Robot", true, 
            "Enable the healing robot in HomeSausage (default: true)");

        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        
        // Initialize RobotHealer
        RobotHealer.Initialize(Logger);
        
        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll();
    }

    private void OnLevelWasLoaded(int level)
    {
        Logger.LogInfo("Map Name: " + Application.loadedLevelName);
        // Initialize robot healer for level 2
        if (level == 2 && EnableHealRobot.Value)
        {
            if (RobotHealer.robotHealerTemplate == null)
            {
                AudioListener.pause = true;
                Application.LoadLevel("circlefriendfightyplace");
            }
            else
            {
                AudioListener.pause = false;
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
        if (level == 3 && EnableHealRobot.Value && RobotHealer.robotHealerTemplate == null)
        {
            var foundRobot = GameObject.Find("RobotHealer");
            if (foundRobot != null)
            {
                RobotHealer.CopyRobotHealer(foundRobot);
                Application.LoadLevel("hub");
            }
            else
            {
                Logger.LogError("RobotHealer not found in Level3!");
            }
        }
    }
    private void InitializeRobotHealer()
    {
        RobotHealer.InitializeRobotHealer();
    }
}
