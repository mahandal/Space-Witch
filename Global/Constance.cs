using UnityEngine;
using System.Collections.Generic;

public class Constance : MonoBehaviour
{
    [Header("Mercenaries")]
    public List<string> mercenaries;

    [Header("Layers")]
    public LayerMask unitLayer;

    // Singleton.
    public static Constance I;

    // + Initialization
    public void Initialize()
    {
        // Singleton.
        if (I == null || I == this)
            I = this;
        else
            Destroy(this);
    }

    // + Levels
    public int RandomLevel(int powerLevel = 0)
    {
        // Initialize level.
        int level = 2;

        // Roll.
        int d1000 = Random.Range(1, 1001);

        // 1% level 1
        // 50% level 2
        // 20% level 3
        // 15% level 4
        // 5% level 5
        // 4% level 6
        // 3% level 7
        // 1.5% level 8
        // 0.5% level 9
        // 0.1% level 10
        if (d1000 < 10)
            level = 1;
        else if (d1000 < 510)
            level = 2;
        else if (d1000 < 710)
            level = 3;
        else if (d1000 < 860)
            level = 4;
        else if (d1000 < 910)
            level = 5;
        else if (d1000 < 950)
            level = 6;
        else if (d1000 < 980)
            level = 7;
        else if (d1000 < 995)
            level = 8;
        else if (d1000 < 1000)
            level = 9;
        else if (d1000 == 1000)
            level = 10;

        // Power level?
        level += powerLevel;

        // Minimum of 1.
        if (level < 1)
            level = 1;

        // Return.
        return level;
    }

    // + Mercenaries

    // Return the name of a random mercenary.
    public string RandomMerc()
    {
        // Roll.
        int index = Random.Range(0, mercenaries.Count);

        // Get merc.
        string merc = mercenaries[index];

        // Return.
        return merc;
    }
}
