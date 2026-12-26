using UnityEngine;
using System;
using System.Collections.Generic;

// Simple class to remember which cards ye've unlocked for each hero.
[Serializable]
public class CardCollection
{
    public List<string> unlockedCards = new List<string>();

    // Default.
    public CardCollection()
    {
        unlockedCards.Add("Goblin Urchin");
        unlockedCards.Add("Sword Fighter");
        unlockedCards.Add("Horn of Attack");
        unlockedCards.Add("Horn of Retreat");
        unlockedCards.Add("Roaming Warrior");
    }

    // Get
    public static CardCollection Get(string leaderName)
    {
        // Get leader bio.
        LeaderBio leaderBio = MainMenu.I.leaderBios[leaderName];

        // Return card collection.
        return leaderBio.cardCollection;
    }
}
