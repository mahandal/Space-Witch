using UnityEngine;
using System;
using System.Collections.Generic;

// Simple class to store our campaign save progress to a json file (and load from it!)
[Serializable]
public class CampaignSave
{
    // The name of the leader we are playing as.
    public string leaderName = "Dreaming Soul";

    // The name of the current star we are on.
    public string currentStarName = "";

    // Our current planet index.
    public int currentPlanetIndex = 1;

    // Campaign's decklist.
    public List<string> decklist = new List<string>();
}
