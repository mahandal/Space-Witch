using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using TMPro;

public class Utility : MonoBehaviour
{
    // + Level Scaling
    public static float LevelScalar(int level = 2)
    {
        // Gain 13% per level above the first.
        return 1f + (0.13f * (level - 1));
    }


    // + Simple helper functions.

    // Level up a card in a deck.
    public static bool LevelCardInDeck(List<string> decklist, string cardName)
    {
        // Get index.
        int index = decklist.IndexOf(cardName);

        // Failed to find?
        if (index < 0)
            return false;

        // Split name into parts.
        string[] parts = cardName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
        {
            // Extract parts.
            string level = parts[1];
            string baseName = parts[2];

            // Increment level.
            int newLevel = Utility.IncrementString(level);

            // Combine name.
            string newName = "Level " + newLevel + " " + baseName;

            // Assign new name.
            decklist[index] = newName;
        }
        else
        {
            // Add level to name.
            string newName = "Level 2 " + cardName;

            // Replace old slot.
            decklist[index] = newName;
        }

        return true;
    }

    // Set a text object for a unit's role, combining their aggression and coloring accordingly.
    public static void SetRoleText(Unit u, TMP_Text t)
    {
        // Units
        if (u.cardType == "Unit")
        {
            // Aggressive.
            if (u.aggression > 0)
            {
                t.text = "Aggressive " + u.role;
                t.color = Color.red;
            }

            // Adventurous.
            else if (u.aggression == 0)
            {
                t.text = "Adventurous " + u.role;
                t.color = Color.yellow;
            }

            // Friendly.
            else
            {
                t.text = "Friendly " + u.role;
                t.color = Color.green;
            }
        }

        // Spells
        if (u.cardType == "Spell")
        {
            t.text = u.role;

            // Blessings
            if (u.role == "Blessing")
                t.color = Color.green;

            // Summons
            if (u.role == "Summon")
                t.color = Color.cyan;

            // Hex
            if (u.role == "Hex")
                t.color = Color.red;

            // Curse
            if (u.role == "Curse")
                t.color = Color.magenta;
        }

        // Structures
        if (u.cardType == "Structure")
        {
            t.text = u.role;

            // Production
            if (u.role == "Production")
                t.color = Color.orange;

            // Farm
            if (u.role == "Farm")
                t.color = Color.green;

            // Turret
            if (u.role == "Turret")
                t.color = Color.red;

            // Wall
            if (u.role == "Wall")
                t.color = Color.grey;
        }

        // Items
        if (u.cardType == "Item")
        {
            t.text = u.role;

            // Food
            if (u.role == "Food")
                t.color = Color.green;

            // Equipment
            if (u.role == "Equipment")
                t.color = Color.grey;

            // Trap
            if (u.role == "Trap")
                t.color = Color.red;
        }
    }

    // Get the mouse cursor's position in grid coordinates.
    public static Vector2 GetMouseCoords()
    {
        // Convert our mouse position to 3d coordinates.
        Vector3 mouseScreen = Mouse.current.position.ReadValue();

        // Set the mouse's z to opposite the camera's, for some reason?
        mouseScreen.z = -Camera.main.transform.position.z;

        // Convert our mouse's 3d coordinates to 2d coordinates.
        Vector2 mouseGrid = Camera.main.ScreenToWorldPoint(mouseScreen);

        // Return!
        return mouseGrid;
    }

    // Append a list of strings to another.
    public static void Append(List<string> a, List<string> b)
    {
        foreach (string s in b)
        {
            a.Add(s);
        }
    }

    // Extract base name from string.
    public static string ExtractBaseName(string cardName)
    {
        // Split name into parts.
        string[] parts = cardName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
        {
            // Extract parts.
            string baseName = parts[2];

            return baseName;
        }
        else
        {
            return cardName;
        }
    }

    // Extract level from string.
    public static int ExtractLevel(string cardName)
    {
        // Split name into parts.
        string[] parts = cardName.Split(' ', 3);

        // Check if the card name has a level.
        if (parts[0] == "Level")
            return int.Parse(parts[1]);
        else
            return 1;
    }

    // Count instances of a string in a list.
    public static int CountStringsInList(List<string> list, string stringToFind)
    {
        return list.Count(s => s == stringToFind);
    }

    // Convert a float representing time into a formatted string.
    public static string TimeString(float time)
    {
        TimeSpan t = TimeSpan.FromSeconds(time);
        string timeString = t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
            : $"{t.Minutes}:{t.Seconds:00}";

        return timeString;
    }

    // Increment an int stored as a string and return the int.
    public static int IncrementString(string s, int amount = 1, int maxValue = int.MaxValue)
    {
        // Attempt to parse the string into an int.
        if (int.TryParse(s, out int value))
        {
            // Get new value.
            int newValue = value + amount;

            // Cap at max.
            if (newValue > maxValue)
                newValue = maxValue;

            // Return new value
            return newValue;
        }
        else
        {
            Debug.LogWarning($"INVALID INPUT: '{s}' is not an integer.");
            return 404;
        }
    }

    // Increment the value within a TMP_Text object, assuming it contains an integer, toward a given value.
    // Amount incremented depends on difference between current value and target value.
    public static void IncrementText(TMP_Text text, int targetValue)
    {
        // Attempt to parse the text object into an int.
        if (int.TryParse(text.text, out int value))
        {
            // Find difference between current value and target value.
            int difference = targetValue - value;

            // If we've reached the target, return.
            if (difference == 0)
                return;

            // + Decide how much to increment.
            // Default to 1.
            int amount = 1;

            // 100: Increase to 4
            if (difference > 100)
                amount = 4;
            // 500: Increase to 8
            if (difference > 500)
                amount = 8;
            // 1,000: Increase to 11
            if (difference > 1000)
                amount = 11;
            // 5,000: Increase to 22
            if (difference > 5000)
                amount = 22;
            // 10,000: Increase to 111
            if (difference > 10000)
                amount = 111;
            // 100,000: Increase to 1,111
            if (difference > 100000)
                amount = 1111;
            // 1,000,000: Increase to 11,111
            if (difference > 1000000)
                amount = 11111;

            // Negative
            if (difference < 0)
                amount = -1;
            if (difference < -100)
                amount = -4;
            if (difference < -500)
                amount = -8;
            if (difference < -1000)
                amount = -11;
            if (difference < -5000)
                amount = -22;
            if (difference < -10000)
                amount = -111;
            if (difference < -100000)
                amount = -1111;
            if (difference < -1000000)
                amount = -11111;

            // Sound effect
            // DJ.I.PlaySound("Tick 3");
            // if (Mathf.Abs(amount) == 1)
            //     DJ.I.PlaySound("Tick");
            // else if (Mathf.Abs(amount) < 100)
            //     DJ.I.PlaySound("Tick 2");
            // else
            //     DJ.I.PlaySound("Tick 3");

            // Get new value.
            int newValue = value + amount;

            // Assign to text object.
            text.text = newValue.ToString();
        }
        else
        {
            Debug.LogWarning($"INVALID INPUT: '{text.text}' on {text.name} is not an integer.");
        }
    }

    // Convert an int to roman numeral format.
    public static string ToRomanNumeral(int number)
    {
        // 0.
        if (number == 0)
            return "";

        // Out of bounds.
        if (number < 0 || number > 3999)
        {
            Debug.LogError("Failing to convert int to roman numeral: " + number);
            return "";
        }

        int[] values =    { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] symbols = { "M",  "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        var sb = new StringBuilder();
        for (int i = 0; i < values.Length; i++)
        {
            while (number >= values[i])
            {
                number -= values[i];
                sb.Append(symbols[i]);
            }
        }
        return sb.ToString();
    }

    // Shuffle a list.
    public static List<T> Shuffle<T>(List<T> list)
    {
        List<T> shuffled = new List<T>(list);
        int n = shuffled.Count;
        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            T value = shuffled[k];
            shuffled[k] = shuffled[n];
            shuffled[n] = value;
        }
        return shuffled;
    }

    // Loads an image from file.
    public static void LoadImage(Image image, string filePath)
    {
        Sprite sprite = Resources.Load<Sprite>(filePath);
        image.sprite = sprite;
    }

    // Loads an image from file.
    public static void LoadImage(SpriteRenderer spriteRenderer, string filePath)
    {
        Sprite sprite = Resources.Load<Sprite>(filePath);
        spriteRenderer.sprite = sprite;
    }

    // SetOpacity
    // Set the opacity for a sprite renderer.
    public static void SetOpacity(SpriteRenderer spriteRenderer, float opacity)
    {
        Color c = spriteRenderer.color;
        c.a = opacity;
        spriteRenderer.color = c;
    }

    // Pop the first element out of a list.
    public static T Pop<T>(List<T> list)
    {
        T first = list[0];
        list.RemoveAt(0);
        return first;
    }

    // // + Saving & Loading

    // // Get the file path to our save file.
    // public static string GetCampaignSaveFilePath()
    // {
    //     return System.IO.Path.Combine(Application.persistentDataPath, "CampaignSaveData.json");
    // }

    // // Get save data.
    // public static CampaignSave GetCampaignSaveData()
    // {
    //     // Get save file path.
    //     string path = GetCampaignSaveFilePath();

    //     // If file doesn't exist, return blank save data.
    //     if (!System.IO.File.Exists(path))
    //         return new CampaignSave();

    //     // Read file into string (in json format).
    //     string json = System.IO.File.ReadAllText(path);

    //     // Convert string into object and return.
    //     return JsonUtility.FromJson<CampaignSave>(json);
    // }

    // // Save our current progress.
    // public static void SaveGame()
    // {
    //     // Campaign?
    //     if (DM.I.gameMode == "Campaign" && MenuManager.I.currentMenu != "Main Menu")
    //     {
    //         // Update our saveData's current star.
    //         MenuManager.I.saveData.currentStarName = StarManager.I.currentStar.myName;

    //         // Update our save data's current planet index.
    //         MenuManager.I.saveData.currentPlanetIndex = StarManager.I.planetIndex;

    //         // Update our save data's leader name.
    //         MenuManager.I.saveData.leaderName = DM.I.goodLeader.myName;
    //     }

    //     // Convert to json.
    //     string json = JsonUtility.ToJson(MenuManager.I.saveData);

    //     // Get save file path.
    //     string path = GetCampaignSaveFilePath();

    //     // Save to file.
    //     System.IO.File.WriteAllText(path, json);
    // }

    // // Reset save data.
    // public static void ResetCampaignSave()
    // {
    //     // Remember stardust.
    //     int stardust = MenuManager.I.saveData.stardust;

    //     // Reset our current star.
    //     StarManager.I.currentStar = StarManager.I.startingStar;
    //     StarManager.I.currentStarName = "";

    //     // Reset our current planet.
    //     StarManager.I.planetIndex = 1;
    //     MenuManager.I.saveData.currentPlanetIndex = 1;

    //     // Reset our leader's name.
    //     // (only visible if ye check yer save data before selecting a leader)
    //     DM.I.goodLeader.myName = "Dreaming Soul";

    //     // Get file path.
    //     string path = GetCampaignSaveFilePath();

    //     // Delete the file!
    //     System.IO.File.Delete(path);

    //     // Reset our save data object.
    //     MenuManager.I.saveData = new CampaignSave();

    //     // Set stardust.
    //     MenuManager.I.saveData.stardust = stardust;

    //     // Save.
    //     SaveGame();
    // }

    // + Scene loading

    // Load the Game scene.
    public static void LoadGameScene()
    {
        // Load the scene.
        SceneManager.LoadScene("Game");
    }

    // Load the Load screen.
    public static void LoadLoadScreen()
    {
        // Load the scene.
        SceneManager.LoadScene("Load Screen");
    }

    // Exit the game.
    public static void ExitGame()
    {
        // Close the application.
        Application.Quit();
    }
}
