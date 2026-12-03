using UnityEngine;
using System;
using System.Collections.Generic;

// Simple class to store meta save data.
[Serializable]
public class MetaSave
{
    // Stardust.
    public int stardust = 0;

    // Unlocked heroes.
    public List<string> unlockedHeroes = new List<string>();

    // Default constructor.
    public MetaSave()
    {
        // Initialize starting hero(es).
        unlockedHeroes.Add("Mercenaries");
        unlockedHeroes.Add("Morgan le Fey");
        unlockedHeroes.Add("Wubalin Brightforge");
        unlockedHeroes.Add("Sybil Solisi");
        unlockedHeroes.Add("Markaus Allstrong");
    }
}
