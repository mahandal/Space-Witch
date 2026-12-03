using UnityEngine;

// Handle saving and loading.
public class SaveData : MonoBehaviour
{
    [Header("Meta")]
    // Meta save data.
    public MetaSave metaSave;

    // Stardust.
    public int stardust = 0;

    [Header("Campaign")]
    // Yer campaign save.
    public CampaignSave campaignSave;

    // Singleton
    public static SaveData I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        I = this;

        // Load meta save data.
        metaSave = LoadMetaSaveData();

        // Load campaign save data.
        campaignSave = LoadCampaignSaveData();
    }

    // + Save
    // Save our current progress.
    public void SaveGame()
    {
        // + Meta
        // Put stardust into meta save.
        metaSave.stardust = stardust;

        // Convert to json;
        string metaJSON = JsonUtility.ToJson(metaSave);

        // Get meta save file path.
        string metaPath = GetMetaSaveFilePath();

        // Save to file.
        System.IO.File.WriteAllText(metaPath, metaJSON);

        // + Grimoire
        foreach (string leaderName in metaSave.unlockedHeroes)
        {
            // Get leader bio.
            LeaderBio leaderBio = MainMenu.I.leaderBios[leaderName];

            // Convert leader's card collection to json.
            string grimoireJSON = JsonUtility.ToJson(leaderBio.cardCollection);

            // Get file path.
            string cardPath = GetGrimoireFilePath(leaderName);

            // Save to file.
            System.IO.File.WriteAllText(cardPath, grimoireJSON);
        }

        // + Campaign
        if (DM.I.gameMode == "Campaign" && MenuManager.I.currentMenu != "Main Menu")
        {
            // Update our current star.
            campaignSave.currentStarName = StarManager.I.currentStar.myName;

            // Update our current planet index.
            campaignSave.currentPlanetIndex = StarManager.I.planetIndex;

            // Update our leader name.
            campaignSave.leaderName = DM.I.goodLeader.myName;

            // Convert to json.
            string campaignJSON = JsonUtility.ToJson(campaignSave);

            // Get save file path.
            string campaignPath = GetCampaignSaveFilePath();

            // Save to file.
            System.IO.File.WriteAllText(campaignPath, campaignJSON);
        }
    }

    // + Meta

    // Load meta save data.
    public MetaSave LoadMetaSaveData()
    {
        // Get meta save file path.
        string path = GetMetaSaveFilePath();

        // If file doesn't exist, start fresh!
        if (!System.IO.File.Exists(path))
            return new MetaSave();

        // Read file into string (in json format).
        string json = System.IO.File.ReadAllText(path);

        // Convert string into object.
        MetaSave rtn = JsonUtility.FromJson<MetaSave>(json);

        // Set stardust.
        stardust = rtn.stardust;

        // Return.
        return rtn;
    }

    // Get meta save file path.
    public static string GetMetaSaveFilePath()
    {
        return System.IO.Path.Combine(Application.persistentDataPath, "MetaSaveData.json");
    }

    // + Grimoire
    // Get the file path to the given leader's card collection.
    public static string GetGrimoireFilePath(string leaderName)
    {
        return System.IO.Path.Combine(Application.persistentDataPath, "Grimoire - " + leaderName + ".json");
    }

    // Load given leader's card collection from json.
    public static CardCollection LoadCardCollection(string leaderName)
    {
        // Get save file path.
        string path = GetGrimoireFilePath(leaderName);

        // If file doesn't exist, return blank save data.
        if (!System.IO.File.Exists(path))
            return new CardCollection();

        // Read file into string (in json format).
        string json = System.IO.File.ReadAllText(path);

        // Convert string into object and return.
        return JsonUtility.FromJson<CardCollection>(json);
    }

    // + Campaign

    // Get the file path to our campaign save file.
    public static string GetCampaignSaveFilePath()
    {
        return System.IO.Path.Combine(Application.persistentDataPath, "CampaignSaveData.json");
    }

    // Load campaign save data.
    public CampaignSave LoadCampaignSaveData()
    {
        // Get save file path.
        string path = GetCampaignSaveFilePath();

        // If file doesn't exist, return blank save data.
        if (!System.IO.File.Exists(path))
            return new CampaignSave();

        // Read file into string (in json format).
        string json = System.IO.File.ReadAllText(path);

        // Convert string into object and return.
        return JsonUtility.FromJson<CampaignSave>(json);
    }

    // Reset save data.
    public void ResetCampaignSave()
    {
        // Reset our current star.
        StarManager.I.currentStar = StarManager.I.startingStar;
        StarManager.I.currentStarName = "";

        // Reset our current planet.
        StarManager.I.planetIndex = 1;
        campaignSave.currentPlanetIndex = 1;

        // Reset our leader's name.
        // (only visible if ye check yer save data before selecting a leader)
        DM.I.goodLeader.myName = "Dreaming Soul";

        // Get file path.
        string path = GetCampaignSaveFilePath();

        // Delete the file!
        System.IO.File.Delete(path);

        // Reset our save data object.
        campaignSave = new CampaignSave();

        // Save.
        SaveGame();
    }
}
