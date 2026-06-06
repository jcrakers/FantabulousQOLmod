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
        
        AdditionalThrowForce = Config.Bind("General", "Additional Throw Force", 5f, 
            new ConfigDescription("Additional force to add to throw actions (default: 5f)", new AcceptableValueRange<float>(0f, 150f)));
        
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
        if (level == 2)
        {
            if (EnableHealRobot.Value)
            {
                if (RobotHealer.robotHealerTemplate == null)
                {
                    AudioListener.pause = true;
                    Application.LoadLevel("circlefriendfightyplace");
                }
                else
                {
                    AudioListener.pause = false;
                    GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
                    if (players.Length > 1)
                    {
                        Logger.LogInfo($"Redundant players found: {players.Length}. Cleaning up...");
                        // Keep players[0], destroy the rest
                        foreach (var player in players)
                        {
                            Destroy(player);
                        }
                    }
                    Invoke("InitializeRobotHealer", 0.3f);
                }
            }
            Invoke("MakeBridgesLarger", 0.3f);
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

        // Fix respawn position in level 7
        if (level == 7)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null)
            {
                PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
                if (playerMovement != null)
                {
                    playerMovement.lastCheckpointPos = new Vector3(-242.8f, 120.0f, -4321.2f);
                }
            }
        }
    }

    public void MakeBridgesLarger()
    {    
        // Find Bridge1 through Bridge4 and add to array
        GameObject[] bridges = new GameObject[4];
        for (int i = 1; i <= 4; i++)
        {
            bridges[i - 1] = GameObject.Find($"Bridge{i}");
        }

        // Loop through bridges and scale them so the player doesn't fall through
        foreach (var bridge in bridges)
        {
            if (bridge != null)
            {
                // Scale the bridge
                bridge.transform.localScale = new Vector3(9f, 0.5f, 4f);
                var pos = bridge.transform.position;
                pos.y -= 0.15f;
                bridge.transform.position = pos;
                
                // Set children's scale to prevent them from being too small
                foreach (Transform child in bridge.transform)
                {
                    child.localScale = new Vector3(0.1f, 2.5f, 0.30f);
                    var childPos = child.localPosition;
                    childPos.y = 0.15f;
                    child.localPosition = childPos;
                }
            }
        }
    }
    
    private void InitializeRobotHealer()
    {
        RobotHealer.InitializeRobotHealer();
    }
}
