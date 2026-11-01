using BepInEx.Logging;
using UnityEngine;

namespace FantabulousQOLmod;

public static class RobotHealer
{
    internal static ManualLogSource Logger;
    public static GameObject robotHealerTemplate;

    public static void Initialize(ManualLogSource logger)
    {
        Logger = logger;
    }

    /// <summary>
    /// Copies the robot healer template from the found robot, because we can't instantiate it directly
    /// </summary>
    /// <param name="foundRobot">The robot to copy</param>
    public static void CopyRobotHealer(GameObject foundRobot)
    {
        robotHealerTemplate = UnityEngine.Object.Instantiate(foundRobot) as GameObject;
        UnityEngine.Object.DontDestroyOnLoad(robotHealerTemplate);
        robotHealerTemplate.SetActive(false);
        Logger.LogInfo($"RobotHealer template loaded: {robotHealerTemplate != null}");
    }

    /// <summary>
    /// Initializes the robot healer in the hub
    /// </summary>
    public static void InitializeRobotHealer()
    {
        if (PlayerPrefs.GetInt("internalSausages") > 1 && PlayerPrefs.GetInt("Sausages") > 1)
        {        
            Vector3 position = new Vector3(-139f, 33.3f, 32.4f);
            Quaternion spawnRotation = Quaternion.Euler(270, 180, 0);
            GameObject robotHealer = Object.Instantiate(robotHealerTemplate, position, spawnRotation) as GameObject;
            robotHealer.SetActive(true);
            robotHealer.name = "HubHealer";

            DialogueLogic _dialogueLogic = robotHealer.GetComponent<DialogueLogic>();

            _dialogueLogic.dialogue = RandomizeDialogue();

            Logger.LogInfo($"HubHealer initialized");
        }
    }

    /// <summary>
    /// Randomizes the dialogue for the robot healer
    /// </summary>
    /// <returns>A random dialogue string</returns>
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
            //"I love Undertail. Sorry, I meant Undertale.",
            "I use to have a lot of friends, but they all died.",
            "I used to be an adventurer like you, until I took an arrow to the knee.",
            "I use to have a faucet for a dick in the old version of the game.",
            "I think I Capboy grossly misunderstood the what their girlfriend wanted when she asked for sausage.",
            "Can you believe how fantastic the graphics are in this game?",
            "I heard you like sausage, so I put some sausage in your sausage so you can sausage while you sausage.",
            "Cool story, bro.",
            "Cool swag!",
            "Can I have some fan art?",
            "Capboy, I remember you're SAUSAGES.",
            //"ChatGPT, generate dialogue for me. No. God no. That's too way cringe!",
            "The Shamrock King is a fraud!",
            "I could go for some sausage right about now.",
            "I could totally beat the Shamrock King in a fight!",
            "My source is I made it the fuck up!",
            "What is this place?",
            "I was supposed to plug the mod developer's socials, so go check j_crakers on YouTube!",
            "I'm not sure if I should be here or not.",
            "Damn.",
            "What's poppin, Jimbo?",
            "I drank too much energy drinks, now I can feel God!",
            "People care about you. You are loved.",
            "Sometimes, I dream about cheese.",
            "Shoutouts to everyone but Jeff.",
            "What the fuck is a Sonic.",
            "Nobody remembers spherefriend orange.",
            "Justice for spherefriend orange!",
            "Be gay, do crimes.",
            "S'cuse me sir, there's someone you've confused me for.",
            "Fuck you.",
            "It's time to kick ass and chew bubble gum... and I'm all out of bubble gum.",
            "You hold the key to my heart, my love.",
            "I'm not sure if I should be here or not.",
            "Where's my RGB Bluetooth heated gamer toilet?",
            "Do you have bones? Do you want some?"
        ];
        return dialogues[new System.Random().Next(dialogues.Length)];
    }
}